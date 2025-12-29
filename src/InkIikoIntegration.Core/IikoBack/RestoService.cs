using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using InkIikoIntegration.Core.Configuration;
using InkIikoIntegration.Core.IikoBack.Dto;
using InkIikoIntegration.Core.Serialization;
using log4net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Globalization;

namespace InkIikoIntegration.Core.IikoBack
{
    public class RestoService
    {
        private ServiceConfiguration _config;
        private ISerializer _serializer;
        private ILog _log = LogManager.GetLogger(typeof(RestoService));

        private ServerInfo _serverInfo;


        public RestoService(ServiceConfiguration config, ISerializer serializer)
        {
            _config = config;
            _serializer = serializer;


            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => { return true; };

            Initialize();
        }

        public void Initialize()
        {
            _serverInfo = GetServiceInfo();
        }

        public async Task<Customer> GetCustomerById(Guid guid)
        {
            try
            {
                var responseStringContent = string.Empty;
                HttpStatusCode responseCode = HttpStatusCode.NoContent;

                GetCustomerByIdRequest request = new GetCustomerByIdRequest(){CustomerId = guid};

                try
                {
                    using (var client = CreateClient())
                    {
                        var @string = _serializer.Serialize(request);

                        var requestStringContent = new StringContent(@string, Encoding.UTF8, "application/xml");

                        var httpRequestMessage = new HttpRequestMessage
                        {
                            Method = HttpMethod.Post,
                            RequestUri = new Uri($"{_config.CrmApiUrl}/resto/services/customer?methodName=getCustomerById"),
                            Content = requestStringContent
                        };

                        InitDefaultHeaders(httpRequestMessage.Headers);

                        var r = await client.SendAsync(httpRequestMessage);
                        responseCode = r.StatusCode;
                        responseStringContent = await r.Content.ReadAsStringAsync();
                        var result = _serializer.Deserialize<Response<BrdDataResponse>>(responseStringContent);

                        _log.Debug($"brdDataLoading=> resultCode={r.StatusCode},content={responseStringContent}");

                        return result.Value.Customers.FirstOrDefault();
                    }
                }
                catch (Exception e)
                {
                    _log.Error($"getCustomerById error statuscode={responseCode}, resultString={responseStringContent}", e);

                    throw;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public async Task<BrdDataResponse> GetAllBrdData()
        {
            var responseStringContent = string.Empty;
            HttpStatusCode responseCode = HttpStatusCode.NoContent;


            BrdDataRequest request = new BrdDataRequest();

            try
            {
                using (var client = CreateClient())
                {
                    var @string = _serializer.Serialize(request);

                    var requestStringContent = new StringContent(@string, Encoding.UTF8, "application/xml");

                    var httpRequestMessage = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri($"{_config.CrmApiUrl}/resto/services/brdDataLoading?methodName=getAllBrdData"),
                        Content = requestStringContent
                    };

                    InitDefaultHeaders(httpRequestMessage.Headers);

                    var r = await client.SendAsync(httpRequestMessage);
                    responseCode = r.StatusCode;
                    responseStringContent = await r.Content.ReadAsStringAsync();
                    var result = _serializer.Deserialize<Response<BrdDataResponse>>(responseStringContent);

                    _log.Debug($"brdDataLoading=> resultCode={r.StatusCode},content={responseStringContent}");

                    return result.Value;
                }
            }
            catch (Exception e)
            {
                _log.Error($"brdDataLoading error statuscode={responseCode}, resultString={responseStringContent}", e);

                throw;
            }
        }

        public async Task<Response<string>> CreateCustomer(Customer customer)
        {
            try
            {
                var responseStringContent = string.Empty;
                HttpStatusCode responseCode = HttpStatusCode.NoContent;

                CreateCustomerRequest request = new CreateCustomerRequest() { Customer = customer };

                try
                {
                    using (var client = CreateClient())
                    {
                        var @string = _serializer.Serialize(request);

                        var requestStringContent = new StringContent(@string, Encoding.UTF8, "application/xml");

                        var httpRequestMessage = new HttpRequestMessage
                        {
                            Method = HttpMethod.Post,
                            RequestUri = new Uri($"{_config.CrmApiUrl}/resto/services/customer?methodName=saveCustomer"),
                            Content = requestStringContent
                        };

                        InitDefaultHeaders(httpRequestMessage.Headers);

                        var r = await client.SendAsync(httpRequestMessage);
                        responseCode = r.StatusCode;
                        responseStringContent = await r.Content.ReadAsStringAsync();
                        var result = _serializer.Deserialize<Response<string>>(responseStringContent);

                        _log.Debug($"saveCustomer=> resultCode={r.StatusCode},content={responseStringContent}");

                        return result;
                    }
                }
                catch (Exception e)
                {
                    _log.Error($"saveCustomer error statuscode={responseCode}, resultString={responseStringContent}", e);

                    throw;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }


        public async Task<List<ReportRow>> GetReportRecords(BuildReportRequest request)
        {
            var response = await GetBuildReport(request);
            List<ReportRow> records = new List<ReportRow>();

            foreach (var data in response.Value.Data)
            {
                ReportRow row = new ReportRow();

                var headers = data.Items.OfType<string>();

                var orgNameHeader = headers.FirstOrDefault(x => x == "JurName");
                int i0 = data.Items.IndexOf(orgNameHeader);
                var val0 = data.Items[i0 + 1] as Val;

                row.OrganizationName = val0.Value;

                var customerNameHeader = headers.FirstOrDefault(x => x == "Delivery.CustomerName");
                int i1 = data.Items.IndexOf(customerNameHeader);
                var val1 = data.Items[i1 + 1] as Val;
                row.CustomerName = val1.Value;

                var orderNubmerHeader = headers.FirstOrDefault(x => x == "OrderNum");
                int i2 = data.Items.IndexOf(orderNubmerHeader);
                var orderNumValue = data.Items[i2 + 1] as Val;
                row.OrderNumber = orderNumValue.Value;


                var cashRegisterNameNumberHeader = headers.FirstOrDefault(x => x == "CashRegisterName.Number");
                int i3 = data.Items.IndexOf(cashRegisterNameNumberHeader);
                var cashRegisterNameNumberValue = data.Items[i3 + 1] as Val;
                row.CashRegisterNumber = cashRegisterNameNumberValue.Value;

                var restaurantSectionHeader = headers.FirstOrDefault(x => x == "RestaurantSection");
                int i4 = data.Items.IndexOf(restaurantSectionHeader);
                var restaurantSectionValue = data.Items[i4 + 1] as Val;
                row.UnitName = restaurantSectionValue.Value;

                var fiscalChequeNumberHeader = headers.FirstOrDefault(x => x == "FiscalChequeNumber");
                int i5 = data.Items.IndexOf(fiscalChequeNumberHeader);
                var fiscalChequeNumberHeaderValue = data.Items[i5 + 1] as Val;
                row.FiscalChequeNumber = fiscalChequeNumberHeaderValue.Value;

                var cashRegisterNameHeader = headers.FirstOrDefault(x => x == "CashRegisterName");
                int i6 = data.Items.IndexOf(cashRegisterNameHeader);
                var cashRegisterNameValue = data.Items[i6 + 1] as Val;
                row.CashRegisterName = cashRegisterNameValue.Value;

                var dishSumIntHeader = headers.FirstOrDefault(x => x == "DishSumInt");
                int i7 = data.Items.IndexOf(dishSumIntHeader);
                var dishSumIntValue = data.Items[i7 + 1] as Val;
                decimal sum;

                if (decimal.TryParse(dishSumIntValue.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out sum))
                {
                    row.Sum = sum;
                }

                var closeTimeHeader = headers.FirstOrDefault(x => x == "CloseTime");
                int i8 = data.Items.IndexOf(closeTimeHeader);
                var closeTimeValue = data.Items[i8 + 1] as Val;

                DateTime dateTime;

                if (DateTime.TryParse(closeTimeValue.Value, out dateTime))
                {
                    row.CloseTime = dateTime;
                }

                var dishCategoryHeader = headers.FirstOrDefault(x => x == "DishCategory");
                int i9 = data.Items.IndexOf(dishCategoryHeader);
                var dishCategoryValue = data.Items[i9 + 1] as Val;
                row.DishCategory = dishCategoryValue.Value;


                var deliveryCustomerPhoneHeader = headers.FirstOrDefault(x => x == "Delivery.CustomerPhone");
                int i10 = data.Items.IndexOf(deliveryCustomerPhoneHeader);
                var deliveryCustomerPhoneValue = data.Items[i10 + 1] as Val;
                row.CustomerPhone = deliveryCustomerPhoneValue.Value;


                var customerCardNumberHeader = headers.FirstOrDefault(x => x == "Delivery.CustomerCardNumber");
                int i11 = data.Items.IndexOf(customerCardNumberHeader);
                var customerCardNumberValue = data.Items[i11 + 1] as Val;
                row.CustomerCard = customerCardNumberValue.Value;



                var sessionNumberHeader = headers.FirstOrDefault(x => x == "SessionNum");
                int i12 = data.Items.IndexOf(sessionNumberHeader);
                var sessionNumberHeaderValue = data.Items[i12 + 1] as Val;
                row.ShiftNumber = sessionNumberHeaderValue.Value;

                var payTypesHeader = headers.FirstOrDefault(x => x == "PayTypes");
                int i13 = data.Items.IndexOf(payTypesHeader);
                var payTypesHeaderValue = data.Items[i13 + 1] as Val;
                row.PayTypes = payTypesHeaderValue.Value;

                var discountTypeHeader = headers.FirstOrDefault(x => x == "OrderDiscount.Type");
                int i14 = data.Items.IndexOf(discountTypeHeader);
                var discountTypeHeaderValue = data.Items[i14 + 1] as Val;
                row.DiscountType = discountTypeHeaderValue.Value;

                records.Add(row);

            }

            return records;
        }

        public async Task<Response<BuildReportResult>> GetBuildReport(BuildReportRequest request)
        {
            var responseStringContent = string.Empty;
            HttpStatusCode responseCode = HttpStatusCode.NoContent;

            try
            {
                using (var client = CreateClient())
                {

                    var @string = _serializer.Serialize(request);

                    StringContent requestStringContent = new StringContent(@string, Encoding.UTF8, "application/xml");

                    Uri requestUri =
                        new Uri($"{_config.CrmApiUrl}/resto/services/olapReport?methodName=buildReport");

                    InitDefaultHeaders(client.DefaultRequestHeaders);

                    var r = await client.PostAsync(requestUri, requestStringContent);
                    responseStringContent = r.Content.ReadAsStringAsync().Result;
                    var result = _serializer.Deserialize<Response<BuildReportResult>>(responseStringContent);

                    _log.Info($"BuildReportResult => resultCode={r.StatusCode},content={responseStringContent}");

                    return result;
                }
            }
            catch (Exception e)
            {
                _log.Error($"BuildReportResult error statuscode={responseCode}, resultString={responseStringContent}", e);
                throw;
            }
        }

        private ServerInfo GetServiceInfo()
        {
            var responseStringContent = string.Empty;
            HttpStatusCode responseCode = HttpStatusCode.NoContent;

            try
            {
                using (var client = CreateClient())
                {
                    var httpRequestMessage = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri($"{_config.CrmApiUrl}/resto/get_server_info.jsp"),
                    };

                    var r = client.SendAsync(httpRequestMessage).Result;
                    responseCode = r.StatusCode;
                    responseStringContent = r.Content.ReadAsStringAsync().Result;
                    var result = _serializer.Deserialize<ServerInfo>(responseStringContent);
                    _log.Info($"get_server_info=> resultCode={r.StatusCode},content={responseStringContent}");

                    return result;
                }
            }
            catch (Exception e)
            {
                _log.Error($"get_server_info error statuscode={responseCode}, resultString={responseStringContent}", e);
                throw;
            }
        }

        private void InitDefaultHeaders(HttpRequestHeaders headers)
        {
            var hash = new SHA1Managed().ComputeHash(Encoding.UTF8.GetBytes(_config.CrmApiPassword));
            var hash0 = string.Concat(hash.Select(b => b.ToString("x2")));

            headers.Add(HttpRequestHeader.ContentType.ToString(), "application/xml");
            headers.Add("X-Resto-ServerEdition", "BACK");
            headers.Add("X-Resto-BackVersion", _serverInfo.Version);
            headers.Add("X-Resto-LoginName", _config.CrmApiUserName);
            headers.Add("X-Resto-PasswordHash", hash0);
        }


        private HttpClient CreateClient()
        {
            HttpClient httpClient = new HttpClient();
            return httpClient;
        }
    }
}
