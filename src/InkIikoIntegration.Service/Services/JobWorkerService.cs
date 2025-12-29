// Warning: Some assembly references could not be resolved automatically. This might lead to incorrect decompilation of some parts,
// for ex. property getter/setter access. To get optimal decompilation results, please manually add the missing references to the list of loaded assemblies.
// InkIikoIntegration.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// InkIikoIntegration.Service.Services.JobWorkerService
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using InkIikoIntegration.Core.Async;
using InkIikoIntegration.Core.Configuration;
using InkIikoIntegration.Core.Extensions;
using InkIikoIntegration.Core.IikoBack;
using InkIikoIntegration.Core.IikoBack.Dto;
using InkIikoIntegration.Core.Services;
using InkIikoIntegration.Core.Services.Dto;
using InkIikoIntegration.Core.Xml;
using InkIikoIntegration.Service.Services;
using log4net;
using Newtonsoft.Json;

namespace InkIikoIntegration.Service.Services
{

    public class JobWorkerService : IDisposable
    {
        private readonly ILog _log;

        private readonly ServiceConfiguration _configuration;

        private readonly FtpService _ftpService;

        private readonly CloudApiService _cloudApiService;

        private readonly RestoService _restoService;

        private Configuration _config;

        private Thread _thread;

        private SimpleThreadState _threadState = SimpleThreadState.StandBy;

        private static readonly object _syncThreadObject = new object();

        private readonly ManualResetEvent _threadEvent = new ManualResetEvent(initialState: false);

        private static object _syncBusyObject = new object();

        public static object _syncObject = new object();

        public JobWorkerService(ServiceConfiguration configuration, FtpService ftpService,
            CloudApiService cloudApiService, RestoService restoService)
        {
            _log = LogManager.GetLogger(typeof(JobWorkerService));
            _configuration = configuration;
            _restoService = restoService;
            _ftpService = ftpService;
            _cloudApiService = cloudApiService;
            _config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        }

        public void Start()
        {
            _threadState = SimpleThreadState.Ready;
            _thread = new Thread(ThreadFunc);
            _thread.IsBackground = true;
            _thread.Start();
        }

        public void Stop()
        {
            TerminateThread();
        }

        private void ThreadFunc(object @object)
        {
            while (_threadState != SimpleThreadState.Terminated)
            {
                if (_threadState == SimpleThreadState.Ready)
                {
                    lock (_syncThreadObject)
                    {
                        DoWork();
                    }

                    Thread.Sleep(10000);
                }
            }

            _threadEvent.Set();
        }

        private void DoWork()
        {
            try
            {
                DateTime now = DateTime.Now;
                _log.Debug($"Start worker function => {now}");
                WorkCustomersLoadPoints();
                WorkShiftReportLoadPoint();
            }
            catch (Exception message)
            {
                _log.Error(message);
                throw;
            }
        }

        private bool IsBusy()
        {
            lock (_syncBusyObject)
            {
                ServiceConfigurationSection config = (ServiceConfigurationSection)_config.GetSection("service-config");
                if (config.CustomerLoadPoints == null)
                {
                    return false;
                }

                List<CustomerLoadPointConfigurationElement> poins = config.CustomerLoadPoints
                    .OrderBy((CustomerLoadPointConfigurationElement x) => x.Order).ToList();
                if (!poins.Any())
                {
                    return false;
                }

                if (poins.Any((CustomerLoadPointConfigurationElement x) => x.Busy))
                {
                    return true;
                }

                return false;
            }
        }

        private void WorkCustomersLoadPoints()
        {
            ServiceConfigurationSection config = (ServiceConfigurationSection)_config.GetSection("service-config");
            DateTime now = DateTime.Now;
            if (config.CustomerLoadPoints == null)
            {
                return;
            }

            List<CustomerLoadPointConfigurationElement> poins = config.CustomerLoadPoints
                .OrderBy((CustomerLoadPointConfigurationElement x) => x.Order).ToList();
            if (!poins.Any() || IsBusy())
            {
                return;
            }

            foreach (CustomerLoadPointConfigurationElement p in poins)
            {
                TimeSpan nowTimeSpan = new TimeSpan(now.Hour, now.Minute, now.Second);
                if (nowTimeSpan < p.Time || (p.Complete && p.CompleteDateTime.HasValue &&
                                             p.CompleteDateTime.Value.Date == now.Date))
                {
                    continue;
                }

                lock (_syncBusyObject)
                {
                    p.Busy = true;
                    p.CompleteDateTime = null;
                    p.Complete = false;
                }

                _config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("service-config");
                Task<string> task = SyncCustomers();
                task.ContinueWith(delegate
                {
                    lock (_syncBusyObject)
                    {
                        p.Busy = false;
                        p.CompleteDateTime = DateTime.Now;
                        p.Complete = true;
                    }

                    _config.Save(ConfigurationSaveMode.Modified);
                    ConfigurationManager.RefreshSection("service-config");
                });
            }
        }

        private void WorkShiftReportLoadPoint()
        {
            ServiceConfigurationSection config = (ServiceConfigurationSection)_config.GetSection("service-config");
            DateTime now = DateTime.Now;
            ShiftReportLoadPointConfigurationElement p = config.ShiftReportLoadPoint;
            if (p == null || p.Busy)
            {
                return;
            }

            TimeSpan nowTimeSpan = new TimeSpan(now.Hour, now.Minute, now.Second);
            if (nowTimeSpan < p.Time ||
                (p.Complete && p.CompleteDateTime.HasValue && p.CompleteDateTime.Value.Date == now.Date))
            {
                return;
            }

            lock (_syncBusyObject)
            {
                p.Busy = true;
                p.CompleteDateTime = null;
                p.Complete = false;
            }

            _config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("service-config");
            Task<string> task = PopulateReportDay();
            task.ContinueWith(delegate
            {
                lock (_syncBusyObject)
                {
                    p.Busy = false;
                    p.CompleteDateTime = DateTime.Now;
                    p.Complete = true;
                }

                _config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("service-config");
            });
        }

        private void TerminateThread()
        {
            lock (_syncThreadObject)
            {
                if (_thread != null && _thread.IsAlive && _threadState != SimpleThreadState.Terminated)
                {
                    _threadState = SimpleThreadState.Terminated;
                    _threadEvent.WaitOne();
                }
            }
        }

        public void Dispose()
        {
            TerminateThread();
        }

        public async Task<string> PopulateReportSummary(DateTime fromDateTime, DateTime toDateTime)
        {
            Stopwatch stopwatch = new Stopwatch();
            try
            {
                _log.Info($"Обработка суточного отчёта => from:{fromDateTime}, to:{toDateTime}");
                List<XmlCustomerFile.Employee> currentCustomers = _ftpService.GetCurrentCustomers();
                _log.Info($"Получение списка текущих клиетов, получено {currentCustomers.Count} строк");
                BuildReportRequest request = BuildReportRequest.CreateRequest(fromDateTime, toDateTime);
                _log.Info($"Получение отчёта по продажам с {fromDateTime} по {toDateTime}");
                List<ReportRow> records = await _restoService.GetReportRecords(request);
                _log.Info("Группировка отчёта по номеру карты");
                IEnumerable<IGrouping<string, ReportRow>> cardGroup = from g in records
                    group g by g.CustomerCard;
                ExportTransaction export = new ExportTransaction
                {
                    ExportTime = DateTime.Now
                };
                export.Transactions = new List<TransactionBase>();
                _log.Info($"Группировка строк, count => {records.Count}");
                foreach (IGrouping<string, ReportRow> kvp in cardGroup)
                {
                    string card = kvp.Key;
                    _log.Info("Поиск клиета по номеру карты " + card + " в локальной БД");
                    if (string.IsNullOrEmpty(card))
                    {
                        _log.Info("Пропускаем позицию заказа => Пустая карта клиента");
                        continue;
                    }

                    XmlCustomerFile.Employee customer = currentCustomers.FirstOrDefault((XmlCustomerFile.Employee x) =>
                        x.Code.Trim().ToUpper() == card.Trim().ToUpper());
                    if (customer == null)
                    {
                        var msg = "Пропускаем позицию заказа =>  Клиент с картой " + card +
                                  " не нейден в локальной БД";
                        _log.Warn(msg);

                        AddLog("PopulateReportSummary " + msg);

                        continue;
                    }

                    _log.Info("Клиент по номеру карты " + card + " найден, CustomerUid => " + customer.CustomerUid);
                    DayTransaction transaction = new DayTransaction
                    {
                        GuidINK = customer.CustomerUid,
                        ClientName = customer.LastName + " " + customer.Name + " " + customer.MiddleName,
                        ClientCard = (customer.Code.Trim() ?? ""),
                        ClientCode = (customer.Code.Trim() ?? ""),
                        Status = 1
                    };
                    if (!Directory.Exists("c:\\temp"))
                    {
                        Directory.CreateDirectory("c:\\temp");
                    }

                    File.WriteAllText(
                        "c:\\temp\\" + kvp.Key + "_" + DateTime.Now.ToString("yyyyMMdd_HH_mm_ss") + ".txt",
                        JsonConvert.SerializeObject(kvp.Select((ReportRow a) =>
                            new { a.PayTypes, a.DishCategory, a.Sum, a.CloseTime, a.CustomerName })));
                    decimal totalSum = kvp.Sum((ReportRow x) => x.Sum);
                    decimal sum0 = kvp
                        .Where((ReportRow x) => !string.IsNullOrEmpty(x.DishCategory) &&
                                                x.DishCategory.ToUpper() == _configuration.DishCategory0.ToUpper())
                        .Sum((ReportRow x) => x.Sum);
                    decimal sum1 = kvp
                        .Where((ReportRow x) => !string.IsNullOrEmpty(x.DishCategory) &&
                                                x.DishCategory.ToUpper() == _configuration.DishCategory1.ToUpper())
                        .Sum((ReportRow x) => x.Sum);
                    Payment p0 = new Payment
                    {
                        Amount = totalSum
                    };
                    Payment p1 = new Payment
                    {
                        General = sum0,
                        TypeName = _configuration.DishCategory0,
                        TypeCode = "SUM0"
                    };
                    Payment p2 = new Payment
                    {
                        Produce = sum1,
                        TypeName = _configuration.DishCategory1,
                        TypeCode = "SUM1"
                    };
                    transaction.PaymentMethods.AddRange(new List<Payment> { p0, p1, p2 });
                    export.Transactions.Add(transaction);
                }

                string fileName = DateTime.Now.ToString("dd-MM-yyyy") + "_" + _configuration.OrganizationOgrn + ".xml";
                _ftpService.UploadShiftFile(export, fileName);
                stopwatch.Stop();
                string message =
                    $"Выгрузка транзакций за смену успешно завершена, затраченное время => {stopwatch.Elapsed}";
                _log.Info(message);
                return message;
            }
            catch (Exception ex)
            {
                Exception e = ex;
                _log.Error(e);
                throw;
            }
        }

        private void AddLog(string msg)
        {
            try
            {
                var filename = Path.Combine("c:\\temp",
                    $"warning_{DateTime.Now.ToString("yyyy-MM-dd")}.log");
                File.AppendAllText(filename, msg + Environment.NewLine);
            }
            catch (Exception e)
            {
                _log.Error("Error c:\\temp", e);
            }
        }

        public async Task<string> PopulateReportDay()
        {
            DateTime date0 = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            DateTime date1 = date0.AddDays(1.0);
            lock (_syncObject)
            {
                return PopulateReport(date0, date1).Result;
            }
        }

        public async Task<string> PopulateReport(DateTime fromDateTime, DateTime toDateTime)
        {
            Stopwatch stopwatch = new Stopwatch();
            try
            {
                _log.Info($"Обработка отчёта => from:{fromDateTime}, to:{toDateTime}");
                stopwatch.Start();
                List<XmlCustomerFile.Employee> currentCustomers = _ftpService.GetCurrentCustomers();
                _log.Info($"Получение списка текущих клиетов, получено {currentCustomers?.Count} строк");
                BuildReportRequest request = BuildReportRequest.CreateRequest(fromDateTime, toDateTime);
                _log.Info($"Получение отчёта по продажам с {fromDateTime} по {toDateTime}");
                List<ReportRow> records = await _restoService.GetReportRecords(request);
                _log.Info(
                    $"Получение отчёта по продажам с {fromDateTime} по {toDateTime}, получено строк => {records.Count}");
                _log.Info("Группировка отчёта по номеру заказа");
                var orderNumGroup = from g in records
                    group g by new { g.OrderNumber, g.CashRegisterNumber };
                _log.Info($"Группировка строк, count => {records.Count}");
                string fileName = DateTime.Now.ToString("dd_MM_yyyy_HH_mm") + "_" + _configuration.OrganizationOgrn;
                string dir = Guid.NewGuid().ToString();
                foreach (var kvp in orderNumGroup)
                {
                    string orderNum = kvp.Key.OrderNumber;
                    _log.Info("Обработка заказа: " + orderNum + " номер кассы " + kvp.Key.CashRegisterNumber);
                    foreach (ReportRow item in kvp)
                    {
                        string card = item.CustomerCard;
                        if (string.IsNullOrEmpty(card))
                        {
                            _log.Info("Пропускаем позицию заказа => Пустая карта клиента");
                            continue;
                        }

                        _log.Info("Поиск клиета по номеру карты " + card + " в локальной БД....");
                        XmlCustomerFile.Employee customer =
                            currentCustomers.FirstOrDefault((XmlCustomerFile.Employee x) =>
                                x.Code.Trim().ToUpper() == card.Trim().ToUpper());
                        if (customer == null)
                        {
                            var msg = "Пропускаем позицию заказа => Клиент c картой " + card +
                                      " не найден в локальной БД";
                            _log.Warn(msg);
                            AddLog("PopulateReport " + msg);
                            continue;
                        }

                        _log.Info("Клиент по номеру карты " + card + " найден, CustomerUid => " + customer.CustomerUid);
                        ExportTransaction export = new ExportTransaction
                        {
                            ExportTime = DateTime.Now
                        };
                        export.Transactions = new List<TransactionBase>();
                        CheqTransaction transaction = new CheqTransaction();
                        transaction.GuidINK = customer.EmployeeUid;
                        transaction.Number = orderNum;
                        transaction.ClientName = customer.LastName + " " + customer.Name + " " + customer.MiddleName;
                        transaction.ClientCard = customer.Code.Trim() ?? "";
                        transaction.ClientCode = customer.Code.Trim() ?? "";
                        transaction.Status = 1;
                        decimal totalSum = kvp.Sum((ReportRow x) => x.Sum);
                        decimal sum0 = kvp
                            .Where((ReportRow x) => !string.IsNullOrEmpty(x.DishCategory) &&
                                                    x.DishCategory.ToUpper() == _configuration.DishCategory0.ToUpper())
                            .Sum((ReportRow x) => x.Sum);
                        decimal sum1 = kvp
                            .Where((ReportRow x) => !string.IsNullOrEmpty(x.DishCategory) &&
                                                    x.DishCategory.ToUpper() == _configuration.DishCategory1.ToUpper())
                            .Sum((ReportRow x) => x.Sum);
                        Payment p0 = new Payment
                        {
                            Amount = totalSum
                        };
                        Payment p1 = new Payment
                        {
                            General = sum0,
                            TypeName = _configuration.DishCategory0,
                            TypeCode = "SUM0"
                        };
                        Payment p2 = new Payment
                        {
                            Produce = sum1,
                            TypeName = _configuration.DishCategory1,
                            TypeCode = "SUM1"
                        };
                        transaction.PaymentMethods.AddRange(new List<Payment> { p0, p1, p2 });
                        transaction.Ogrn = _configuration.OrganizationOgrn;
                        transaction.OrganizationName = item.OrganizationName;
                        transaction.UnitName = item.UnitName;
                        transaction.FiscalChequeNumber = item.FiscalChequeNumber;
                        transaction.CashRegisterCode = item.CashRegisterNumber;
                        transaction.СashregisterName = item.CashRegisterName;
                        transaction.Date = item.CloseTime.ToString("dd.MM.yyyy HH:mm:ss");
                        transaction.Shift = item.ShiftNumber;
                        transaction.GuidTrans =
                            item.CashRegisterNumber + "_" + item.ShiftNumber + "_" + item.OrderNumber;
                        export.Transactions.Add(transaction);
                        string orderNumFile = item.CashRegisterNumber + "_" + item.ShiftNumber + "_" +
                                              item.OrderNumber + "_" + _configuration.OrganizationOgrn + ".xml";
                        _ftpService.AddFile(dir, orderNumFile, export);
                    }
                }

                _ftpService.ZipFiles(dir, fileName);
                stopwatch.Stop();
                string message =
                    $"Выгрузка транзакций за смену успешно завершена, затраченное время => {stopwatch.Elapsed}";
                _log.Info(message);
                return message;
            }
            catch (Exception ex)
            {
                Exception e = ex;
                _log.Error(e);
                throw;
            }
        }

        public async Task<string> SyncCustomers()
        {
            Stopwatch stopwatch = new Stopwatch();
            XmlCustomerFile file = null;
            try
            {
                stopwatch.Start();
                _log.Info("Начало синхронизации гостей");
                file = _ftpService.DiffCustomers();
                _log.Info($"Список гостей получен, count {file.Employees.Count}");
                int i;
                for (i = 0; i < file.Employees.Count; i++)
                {
                    XmlCustomerFile.Employee employee = file.Employees[i];
                    DateTime now = DateTime.Now;
                    string track = file.Employees[i].PassNumber;
                    string cardNumber = employee.Code.Trim();
                    DateTime dismissDate = file.Employees[i].DismissDate;
                    _log.Debug($"{i}.{Environment.NewLine}{file.Employees[i]}");
                    CustomerInfo customerInfo = null;
                    try
                    {
                        customerInfo =
                            await _cloudApiService.SearchCustomerByCardNumber(_configuration.OrganizationId,
                                cardNumber);
                    }
                    catch (Exception message)
                    {
                        _log.Info(message);
                    }

                    if (dismissDate > DateTime.MinValue && now >= dismissDate)
                    {
                        _log.Info("Наступила дата увольнения, ищём гостя по коду: " + cardNumber);
                        if (customerInfo != null)
                        {
                            _log.Info("Гость по cardNumber: " + cardNumber + " найден. UserData:" +
                                      customerInfo.UserData + ", Phone:" + customerInfo.Phone + ".");
                            if (customerInfo.Cards != null && customerInfo.Cards.Any())
                            {
                                _log.Debug("Карты гостя =>");
                                foreach (Card card in customerInfo.Cards)
                                {
                                    _log.Debug($"{card}");
                                    try
                                    {
                                        await _cloudApiService.DeleteCardFromCustomer(_configuration.OrganizationId,
                                            customerInfo.Id, card.Track);
                                        _log.Debug("Карта " + card.Id + ", отвязана от клиента");
                                    }
                                    catch (Exception message2)
                                    {
                                        _log.Error(message2);
                                    }
                                }
                            }

                            try
                            {
                                if (customerInfo.Categories == null || !customerInfo.Categories.Any((Category x) =>
                                        x.Id == _configuration.DismissCategoryId))
                                {
                                    CategoryForCustomerRequest categoryForCustomerRequest =
                                        new CategoryForCustomerRequest
                                        {
                                            OrganizationId = _configuration.OrganizationId
                                        };
                                    categoryForCustomerRequest.CustomerId = customerInfo.Id;
                                    categoryForCustomerRequest.CategoryId = _configuration.DismissCategoryId;
                                    _cloudApiService.AddCategoryForCustomer(categoryForCustomerRequest).Wait();
                                    _log.Info("Установка категории уволенные для гостя => успех");
                                }
                            }
                            catch (Exception message3)
                            {
                                _log.Error(message3);
                            }
                        }
                        else
                        {
                            _log.Warn("Гость по cardNumber: " + cardNumber + " не найден.");
                        }

                        _log.Info("Обработка удаления завершена");
                        continue;
                    }

                    if (string.IsNullOrEmpty(track))
                    {
                        _log.Info("Номер пропуска гостя пустой, переходим к следующему гостю.");
                        continue;
                    }

                    CustomerRequest customerRequest = new CustomerRequest();
                    string stingObject = employee.SerializeObject();
                    string phone = string.Empty;
                    CustomerInfo extUser = null;
                    for (int j = 0; j < 10; j++)
                    {
                        string rnd7 = RandomDigits(7);
                        phone = "+7100" + rnd7;
                        _log.Info("Сгенерированный телефон => " + phone);
                        try
                        {
                            extUser = _cloudApiService.SearchCustomerByPhone(_configuration.OrganizationId, phone)
                                .Result;
                        }
                        catch (Exception arg)
                        {
                            _log.Info($"Ошибка поиска пользователя по телефону => {arg}");
                        }

                        if (extUser == null)
                        {
                            break;
                        }
                    }

                    string passNumber = file.Employees[i].PassNumber;
                    _log.Info("Оригинальный номер пропуска => " + passNumber);
                    string t = passNumber;
                    _log.Info("Новый номер пропуска => " + t);
                    string customerId;
                    if (customerInfo == null)
                    {
                        customerRequest.Phone = phone;
                        _log.Info("Создание нового гостя, Phone=> " + customerRequest.Phone);
                        customerRequest.CardTrack = t;
                        customerRequest.Name = file.Employees[i].Name;
                        customerRequest.SurName = file.Employees[i].LastName;
                        customerRequest.MiddleName = file.Employees[i].MiddleName;
                        customerRequest.ShouldReceivePromoActionsInfo = true;
                        customerRequest.CardNumber = file.Employees[i].Code.Trim();
                        customerRequest.OrganizationId = _configuration.OrganizationId;
                        customerRequest.UserData = SecurityElement.Escape(stingObject);
                    }
                    else
                    {
                        customerId = customerInfo.Id;
                        _log.Info("Обновление гостя =>  " + customerId + ", phone " + customerInfo.Phone);
                        customerRequest.CardTrack = t;
                        customerRequest.Name = file.Employees[i].Name;
                        customerRequest.SurName = file.Employees[i].LastName;
                        customerRequest.MiddleName = file.Employees[i].MiddleName;
                        customerRequest.ShouldReceivePromoActionsInfo = true;
                        customerRequest.CardNumber = file.Employees[i].Code.Trim();
                        customerRequest.OrganizationId = _configuration.OrganizationId;
                        customerRequest.Phone = customerInfo.Phone;
                        customerRequest.UserData = SecurityElement.Escape(stingObject);
                        if (customerInfo.Cards != null)
                        {
                            Card extCard = customerInfo.Cards.FirstOrDefault((Card x) =>
                                x.Number.Trim().ToUpper() == file.Employees[i].Code.Trim().ToUpper());
                            if (extCard != null && extCard.Track.ToUpper() != t.ToUpper())
                            {
                                _log.Info("К гостю привязана карта с номером =>  " + extCard.Number + " и треком " +
                                          extCard.Track + ". Удаляем..");
                                try
                                {
                                    _cloudApiService.DeleteCardFromCustomer(_configuration.OrganizationId, customerId,
                                        extCard.Track).Wait();
                                    _log.Info("карта с номером =>  " + extCard.Number + " и треком " + extCard.Track +
                                              " успешно удалена");
                                }
                                catch (Exception ex)
                                {
                                    Exception e = ex;
                                    _log.Warn(e);
                                }
                            }
                        }
                    }

                    customerId = (await _cloudApiService.CreateOrUpdateCustomer(customerRequest)).Id;
                    try
                    {
                        try
                        {
                            CustomerToProgramRequest request = new CustomerToProgramRequest
                            {
                                OrganizationId = _configuration.OrganizationId
                            };
                            request.CustomerId = customerId;
                            request.ProgramId = _configuration.ProgramId;
                            UserWalletIdResponse c2p = await _cloudApiService.AddCustomerToProgram(request);
                            _log.Info("Добавление гостя к программе => " + c2p.UserWalletId);
                        }
                        catch (Exception ex)
                        {
                            Exception e2 = ex;
                            _log.Warn(e2);
                        }

                        try
                        {
                            if (customerInfo == null || customerInfo.Categories == null ||
                                !customerInfo.Categories.Any((Category x) => x.Id == _configuration.GuestCategoryId))
                            {
                                CategoryForCustomerRequest categoryForCustomerRequest2 = new CategoryForCustomerRequest
                                {
                                    OrganizationId = _configuration.OrganizationId
                                };
                                categoryForCustomerRequest2.CustomerId = customerId;
                                categoryForCustomerRequest2.CategoryId = _configuration.GuestCategoryId;
                                await _cloudApiService.AddCategoryForCustomer(categoryForCustomerRequest2);
                                _log.Info("Установка категории для гостя => успех");
                            }
                        }
                        catch (Exception ex)
                        {
                            Exception e3 = ex;
                            _log.Warn(e3);
                        }

                        try
                        {
                            if (customerInfo != null && customerInfo.Categories != null &&
                                customerInfo.Categories.Any((Category x) => x.Id == _configuration.DismissCategoryId))
                            {
                                CategoryForCustomerRequest removeCategoryForCustomerRequest =
                                    new CategoryForCustomerRequest
                                    {
                                        OrganizationId = _configuration.OrganizationId
                                    };
                                removeCategoryForCustomerRequest.CustomerId = customerId;
                                removeCategoryForCustomerRequest.CategoryId = _configuration.DismissCategoryId;
                                await _cloudApiService.DeleteCategoryForCustomer(removeCategoryForCustomerRequest);
                                _log.Info("Удаление гостя из группы уволенные => успех");
                            }
                        }
                        catch (Exception ex)
                        {
                            Exception ex2 = ex;
                            _log.Warn(ex2);
                        }
                    }
                    catch (AggregateException message4)
                    {
                        _log.Error(message4);
                        throw;
                    }
                }

                File.Replace(file.TmpFilePath, file.FilePath, null, ignoreMetadataErrors: true);
                stopwatch.Stop();
                string message5 = $"Синхронизация гостей успешно завершена, затраченное время => {stopwatch.Elapsed}";
                _log.Info(message5);
                return message5;
            }
            catch (Exception ex)
            {
                Exception e4 = ex;
                _log.Error("Ошибка синхронизации списка гостей", e4);
                throw;
            }
            finally
            {
               // int num;
               // if (num >= 0)
              //  {
              //  }
            }
        }

        public async Task<string> SyncAllCustomers()
        {
            Stopwatch stopwatch = new Stopwatch();
            XmlCustomerFile file = null;
            ServiceConfigurationSection config = (ServiceConfigurationSection)_config.GetSection("service-config");
            string currentCustomerCode = string.Empty;
            string lastCustomerCode = config.LastCustomerCode;
            try
            {
                stopwatch.Start();
                _log.Info("Начало синхронизации гостей.LastCustomerCode =>" + lastCustomerCode);
                file = _ftpService.DownloadCustomers();
                _log.Info($"Список гостей получен, count {file.Employees.Count}");
                int k = 0;
                if (!string.IsNullOrEmpty(lastCustomerCode))
                {
                    _log.Debug("Начало синхронизации гостей.LastCustomerCode => " + lastCustomerCode +
                               ", поиск гостя по коду");
                    XmlCustomerFile.Employee empl =
                        file.Employees.FirstOrDefault((XmlCustomerFile.Employee x) => x.Code.Trim() == lastCustomerCode.Trim());
                    if (empl != null)
                    {
                        int index = file.Employees.IndexOf(empl);
                        _log.Debug($"Гость найден => {empl.LastName}, находим его индекс => {index}");
                        if (index >= 0)
                        {
                            k = index;
                        }
                    }
                }

                int i;
                for (i = k; i < file.Employees.Count; i++)
                {
                    XmlCustomerFile.Employee employee = file.Employees[i];
                    currentCustomerCode = employee.Code.Trim();
                    DateTime now = DateTime.Now;
                    string track = file.Employees[i].PassNumber;
                    string cardNumber = employee.Code.Trim();
                    DateTime dismissDate = file.Employees[i].DismissDate;
                    _log.Debug($"{i}.{Environment.NewLine}{file.Employees[i]}");
                    CustomerInfo customerInfo = null;
                    try
                    {
                        customerInfo =
                            await _cloudApiService.SearchCustomerByCardNumber(_configuration.OrganizationId,
                                cardNumber);
                    }
                    catch (Exception message)
                    {
                        _log.Info(message);
                    }

                    if (dismissDate > DateTime.MinValue && now >= dismissDate)
                    {
                        _log.Info("Наступила дата увольнения, ищём гостя по коду: " + cardNumber);
                        if (customerInfo != null)
                        {
                            _log.Info("Гость по cardNumber: " + cardNumber + " найден. UserData:" +
                                      customerInfo.UserData + ", Phone:" + customerInfo.Phone + ".");
                            if (customerInfo.Cards != null && customerInfo.Cards.Any())
                            {
                                _log.Debug("Карты гостя =>");
                                foreach (Card card in customerInfo.Cards)
                                {
                                    _log.Debug($"{card}");
                                    try
                                    {
                                        await _cloudApiService.DeleteCardFromCustomer(_configuration.OrganizationId,
                                            customerInfo.Id, card.Track);
                                        _log.Debug("Карта " + card.Id + ", отвязана от клиента");
                                    }
                                    catch (Exception message2)
                                    {
                                        _log.Error(message2);
                                    }
                                }
                            }

                            try
                            {
                                if (customerInfo.Categories == null || !customerInfo.Categories.Any((Category x) =>
                                        x.Id == _configuration.DismissCategoryId))
                                {
                                    CategoryForCustomerRequest categoryForCustomerRequest =
                                        new CategoryForCustomerRequest
                                        {
                                            OrganizationId = _configuration.OrganizationId
                                        };
                                    categoryForCustomerRequest.CustomerId = customerInfo.Id;
                                    categoryForCustomerRequest.CategoryId = _configuration.DismissCategoryId;
                                    _cloudApiService.AddCategoryForCustomer(categoryForCustomerRequest).Wait();
                                    _log.Info("Установка категории уволенные для гостя => успех");
                                }
                            }
                            catch (Exception message3)
                            {
                                _log.Error(message3);
                            }
                        }
                        else
                        {
                            _log.Warn("Гость по cardNumber: " + cardNumber + " не найден.");
                        }

                        _log.Info("Обработка удаления завершена");
                        continue;
                    }

                    if (string.IsNullOrEmpty(track))
                    {
                        _log.Info("Номер пропуска гостя пустой, переходим к следующему гостю.");
                        continue;
                    }

                    CustomerRequest customerRequest = new CustomerRequest();
                    string stingObject = employee.SerializeObject();
                    string phone = string.Empty;
                    CustomerInfo extUser = null;
                    for (int j = 0; j < 10; j++)
                    {
                        string rnd7 = RandomDigits(7);
                        phone = "+7100" + rnd7;
                        _log.Info("Сгенерированный телефон => " + phone);
                        try
                        {
                            extUser = _cloudApiService.SearchCustomerByPhone(_configuration.OrganizationId, phone)
                                .Result;
                        }
                        catch (Exception arg)
                        {
                            _log.Info($"Ошибка поиска пользователя по телефону => {arg}");
                        }

                        if (extUser == null)
                        {
                            break;
                        }
                    }

                    string passNumber = file.Employees[i].PassNumber;
                    _log.Info("Оригинальный номер пропуска => " + passNumber);
                    string t = passNumber.PadLeft(10, '0');
                    _log.Info("Новый номер пропуска => " + t);
                    string customerId;
                    if (customerInfo == null)
                    {
                        customerRequest.Phone = phone;
                        _log.Info("Создание нового гостя, Phone=> " + customerRequest.Phone);
                        customerRequest.CardTrack = t;
                        customerRequest.Name = file.Employees[i].Name;
                        customerRequest.SurName = file.Employees[i].LastName;
                        customerRequest.MiddleName = file.Employees[i].MiddleName;
                        customerRequest.ShouldReceivePromoActionsInfo = true;
                        customerRequest.CardNumber = file.Employees[i].Code.Trim();
                        customerRequest.OrganizationId = _configuration.OrganizationId;
                        customerRequest.UserData = SecurityElement.Escape(stingObject);
                    }
                    else
                    {
                        customerId = customerInfo.Id;
                        _log.Info("Обновление гостя =>  " + customerId + ", phone " + customerInfo.Phone);
                        customerRequest.CardTrack = t;
                        customerRequest.Name = file.Employees[i].Name;
                        customerRequest.SurName = file.Employees[i].LastName;
                        customerRequest.MiddleName = file.Employees[i].MiddleName;
                        customerRequest.ShouldReceivePromoActionsInfo = true;
                        customerRequest.CardNumber = file.Employees[i].Code.Trim();
                        customerRequest.OrganizationId = _configuration.OrganizationId;
                        customerRequest.Phone = customerInfo.Phone;
                        customerRequest.UserData = SecurityElement.Escape(stingObject);
                        if (customerInfo.Cards != null)
                        {
                            Card extCard = customerInfo.Cards.FirstOrDefault((Card x) =>
                                x.Number.ToUpper() == file.Employees[i].Code.Trim());
                            if (extCard != null && extCard.Track.ToUpper() != t.ToUpper())
                            {
                                _log.Info("К гостю привязана карта с номером =>  " + extCard.Number + " и треком " +
                                          extCard.Track + ". Удаляем..");
                                try
                                {
                                    _cloudApiService.DeleteCardFromCustomer(_configuration.OrganizationId, customerId,
                                        extCard.Track).Wait();
                                    _log.Info("карта с номером =>  " + extCard.Number + " и треком " + extCard.Track +
                                              " успешно удалена");
                                }
                                catch (Exception ex)
                                {
                                    Exception e = ex;
                                    _log.Warn(e);
                                }
                            }
                        }
                    }

                    customerId = (await _cloudApiService.CreateOrUpdateCustomer(customerRequest)).Id;
                    try
                    {
                        try
                        {
                            CustomerToProgramRequest request = new CustomerToProgramRequest
                            {
                                OrganizationId = _configuration.OrganizationId
                            };
                            request.CustomerId = customerId;
                            request.ProgramId = _configuration.ProgramId;
                            UserWalletIdResponse c2p = await _cloudApiService.AddCustomerToProgram(request);
                            _log.Info("Добавление гостя к программе => " + c2p.UserWalletId);
                        }
                        catch (Exception ex)
                        {
                            Exception e2 = ex;
                            _log.Warn(e2);
                        }

                        try
                        {
                            if (customerInfo == null || customerInfo.Categories == null ||
                                !customerInfo.Categories.Any((Category x) => x.Id == _configuration.GuestCategoryId))
                            {
                                CategoryForCustomerRequest categoryForCustomerRequest2 = new CategoryForCustomerRequest
                                {
                                    OrganizationId = _configuration.OrganizationId
                                };
                                categoryForCustomerRequest2.CustomerId = customerId;
                                categoryForCustomerRequest2.CategoryId = _configuration.GuestCategoryId;
                                await _cloudApiService.AddCategoryForCustomer(categoryForCustomerRequest2);
                                _log.Info("Установка категории для гостя => успех");
                            }
                        }
                        catch (Exception ex)
                        {
                            Exception e3 = ex;
                            _log.Warn(e3);
                        }

                        try
                        {
                            if (customerInfo != null && customerInfo.Categories != null &&
                                customerInfo.Categories.Any((Category x) => x.Id == _configuration.DismissCategoryId))
                            {
                                CategoryForCustomerRequest removeCategoryForCustomerRequest =
                                    new CategoryForCustomerRequest
                                    {
                                        OrganizationId = _configuration.OrganizationId
                                    };
                                removeCategoryForCustomerRequest.CustomerId = customerId;
                                removeCategoryForCustomerRequest.CategoryId = _configuration.DismissCategoryId;
                                await _cloudApiService.DeleteCategoryForCustomer(removeCategoryForCustomerRequest);
                                _log.Info("Удаление гостя из группы уволенные => успех");
                            }
                        }
                        catch (Exception ex)
                        {
                            Exception ex2 = ex;
                            _log.Warn(ex2);
                        }
                    }
                    catch (AggregateException message4)
                    {
                        _log.Error(message4);
                        throw;
                    }
                }

                stopwatch.Stop();
                string message5 = $"Синхронизация гостей успешно завершена, затраченное время => {stopwatch.Elapsed}";
                _log.Info(message5);
                config.LastCustomerCode = string.Empty;
                return message5;
            }
            catch (Exception ex)
            {
                Exception e4 = ex;
                _log.Error("Ошибка синхронизации списка гостей", e4);
                string errorMsg = "Ошибка синхронизации списка гостей " + e4.Message;
                config.LastCustomerCode = currentCustomerCode;
                return errorMsg;
            }
            finally
            {
                _config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("service-config");
            }
        }

        private string RandomDigits(int length)
        {
            Random random = new Random();
            string s = string.Empty;
            for (int i = 0; i < length; i++)
            {
                s += random.Next(10);
            }

            return s;
        }
    }
}