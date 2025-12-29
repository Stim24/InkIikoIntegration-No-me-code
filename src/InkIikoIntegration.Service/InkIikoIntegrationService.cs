using log4net;
using log4net.Config;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace InkIikoIntegration.Service
{
    partial class InkIikoIntegrationService : ServiceBase
    {
        private static ILog _log;

        public InkIikoIntegrationService()
        {
            InitializeComponent();
        }

        private static void Main(string[] args)
        {
            try
            {
                XmlConfigurator.Configure();
                bool console = true;
                _log = LogManager.GetLogger(typeof(InkIikoIntegrationService));

                //Parser.Default.ParseArguments<Options>(args)
                //    .WithParsed<Options>(o =>
                //    {
                //        if (o.Console)
                //        {
                //            Console.WriteLine($"Консольный режим включен. Текущий аргумент: -c {o.Console}");
                //            Console.WriteLine("Приложение запущено в консольном режиме!");
                //            console = true;
                //        }
                //        else
                //        {
                //            Console.WriteLine($"Текущий аргумент: -c {o.Console}");
                //            _log.Info($"Текущий аргумент: -c {o.Console}");
                //            console = false;
                //        }
                //    });

                var service = new InkIikoIntegrationService();


                if (console)
                {
                    service.OnStart(args);
                    Console.Title = "InkIikoIntegrationService";

                    Console.WriteLine("InkIikoIntegrationService запущен. Нажмите ENTER для остановки...");
                    Console.ReadLine();
                    service.OnStop();
                }
                else
                {
                    Run(service);
                }
            }
            catch (Exception e)
            {
                _log.Error(e);
                throw;
            }

        }

        protected override void OnStart(string[] args)
        {
            try
            {
                AutoLog = false;

                if (EventLog.SourceExists("InkIikoEventLogSource") == false)
                {
                    EventLog.CreateEventSource("InkIikoEventLogSource", "InkIikoEventLog");
                }

                _inkIikoEventLog.Source = "InkIikoEventLogSource";

                _inkIikoEventLog.WriteEntry("InkIikoIntegrationService OnStart.....", EventLogEntryType.Information);
                Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
                _inkIikoEventLog.WriteEntry(string.Format("Текущая директория {0}", AppDomain.CurrentDomain.BaseDirectory));

                Core.CoreObject.Instance.Initialize();
                _inkIikoEventLog.WriteEntry("Инициализация InkIikoIntegrationService успешно завершена", EventLogEntryType.SuccessAudit);
                _inkIikoEventLog.WriteEntry("Приложение InkIikoIntegrationService запущено", EventLogEntryType.Information);

            }
            catch (Exception e)
            {
                _log.Error(e);
                _inkIikoEventLog.WriteEntry($"Ошибка запуска InkIikoIntegrationService=> {e.Message}", EventLogEntryType.Error);
                Environment.Exit(-1);
            }
        }

        protected override void OnStop()
        {
            _inkIikoEventLog.WriteEntry("Приложение InkIikoIntegrationService остановлено", EventLogEntryType.Information);
        }
    }
}
