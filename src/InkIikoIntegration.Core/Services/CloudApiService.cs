using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using InkIikoIntegration.Core.Exceptions;
using InkIikoIntegration.Core.Services.Dto;
using log4net;
using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services
{
    public class CloudApiService
    {
        private string _serviceUrl;
        private string _apiKey;

        private ILog _logger;

        private AccessTokenResponse _accessTokenResponse;

        public CloudApiService(string serviceUrl, string apiKey)
        {

            _logger = LogManager.GetLogger(typeof(CloudApiService));
            _serviceUrl = serviceUrl;
            _apiKey = apiKey;
        }

        public async Task<AccessTokenResponse> Login()
        {
            using (HttpClient client = new HttpClient())
            {
                AccessTokenRequest request = new AccessTokenRequest() { ApiLogin = _apiKey };
                var requestString = JsonConvert.SerializeObject(request);
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_serviceUrl}/api/1/access_token", body);
                var stringResponse = await response.Content.ReadAsStringAsync();
                _accessTokenResponse = JsonConvert.DeserializeObject<AccessTokenResponse>(stringResponse);
                if (_accessTokenResponse != null)
                {
                    _accessTokenResponse.TokenDateTime = DateTime.Now;
                }

                
                return _accessTokenResponse;
            }
        }

        public async Task<OrganizationsResponse> GetOrganizations()
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                GetOrganizationsRequest request = new GetOrganizationsRequest() { ReturnAdditionalInfo = true, IncludeDisabled = true};
                var requestString = JsonConvert.SerializeObject(request);
                _logger.Debug($"GetOrganizations, request => {requestString}");
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/organizations", body);
                var stringResponse = await response.Content.ReadAsStringAsync();

                _logger.Debug($"GetOrganizations, response => code:{response.StatusCode},  content:{stringResponse}");

                var orgResponse = JsonConvert.DeserializeObject<OrganizationsResponse>(stringResponse);

                return orgResponse;
            }
        }

        public async Task<ProgramResponse> GetPrograms(string organizationId)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                GetProgramsRequest request = new GetProgramsRequest() { WithoutMarketingCampaigns = true, OrganizationId = organizationId };
                var requestString = JsonConvert.SerializeObject(request);

                _logger.Debug($"GetPrograms, request => {requestString}");
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/program", body);
                var stringResponse = await response.Content.ReadAsStringAsync();


                _logger.Debug($"GetPrograms, response => code:{response.StatusCode},  content:{stringResponse}");

                var programResponse = JsonConvert.DeserializeObject<ProgramResponse>(stringResponse);

                return programResponse;
            }
        }

        public async Task<IdResponse> CreateOrUpdateCustomer(CustomerRequest request)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                var requestString = JsonConvert.SerializeObject(request);

                _logger.Debug($"CreateOrUpdateCustomer, request => {requestString}");

                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer/create_or_update", body);
                var stringResponse = await response.Content.ReadAsStringAsync();
                _logger.Debug($"CreateOrUpdateCustomer, response => code:{response.StatusCode},  content:{stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    throw new CloudApiException(error);
                }


                var orgResponse = JsonConvert.DeserializeObject<IdResponse>(stringResponse);

                return orgResponse;
            }
        }

        public async Task<UserWalletIdResponse> AddCustomerToProgram(CustomerToProgramRequest request)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                var requestString = JsonConvert.SerializeObject(request);
                _logger.Debug($"AddCustomerToProgram, request => {requestString}");

                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer/program/add", body);

                var stringResponse = await response.Content.ReadAsStringAsync();
                _logger.Debug($"AddCustomerToProgram, response => code:{response.StatusCode}, content:{stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    throw new CloudApiException(error);
                }

                var r = JsonConvert.DeserializeObject<UserWalletIdResponse>(stringResponse);

                return r;
            }
        }

        public async Task<GuestCategoriesResponse> GetGuestCategories(string organizationId)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                OrganizationRequest request = new OrganizationRequest() {OrganizationId = organizationId };
                var requestString = JsonConvert.SerializeObject(request);
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer_category", body);
                var stringResponse = await response.Content.ReadAsStringAsync();
                var r = JsonConvert.DeserializeObject<GuestCategoriesResponse>(stringResponse);

                return r;
            }
        }

        public async Task<EmptyResponse> AddCategoryForCustomer(CategoryForCustomerRequest request)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                var requestString = JsonConvert.SerializeObject(request);
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer_category/add", body);

                _logger.Debug($"AddCategoryForCustomer, request => {requestString}");

                var stringResponse = await response.Content.ReadAsStringAsync();

                _logger.Debug($"AddCategoryForCustomer, response => {stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    throw new CloudApiException(error);
                }


                var r = JsonConvert.DeserializeObject<EmptyResponse>(stringResponse);

                return r;
            }
        }


        public async Task<EmptyResponse> DeleteCategoryForCustomer(CategoryForCustomerRequest request)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                var requestString = JsonConvert.SerializeObject(request);
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer_category/remove", body);

                _logger.Debug($"DeleteCategoryForCustomer, request => {requestString}");

                var stringResponse = await response.Content.ReadAsStringAsync();

                _logger.Debug($"DeleteCategoryForCustomer, response => {stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    throw new CloudApiException(error);
                }


                var r = JsonConvert.DeserializeObject<EmptyResponse>(stringResponse);

                return r;
            }
        }

        public async Task<CustomerInfo> SearchCustomerByCardNumber(string organizationId, string cardNumber)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                SearchCustomerByCardRequest request = new SearchCustomerByCardRequest() { OrganizationId = organizationId, CardNumber = cardNumber };
                var requestString = JsonConvert.SerializeObject(request);

                _logger.Debug($"SearchCustomerByCardNumber, request => {requestString}");
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer/info", body);
                
                var stringResponse = await response.Content.ReadAsStringAsync();
                _logger.Debug($"SearchCustomerByCardNumber, response => code:{response.StatusCode}, content:{stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    throw new CloudApiException(error);
                }

                var r = JsonConvert.DeserializeObject<CustomerInfo>(stringResponse);

                return r;
            }
        }

        public async Task<EmptyResponse> DeleteCardFromCustomer(string organizationId, string customerId, string cardTrack)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                DeleteCardFromCustomerRequest request = new DeleteCardFromCustomerRequest() { OrganizationId = organizationId, CardTrack = cardTrack, CustomerId = customerId};
                var requestString = JsonConvert.SerializeObject(request);
                _logger.Debug($"DeleteCardFromCustomer, request => {requestString}");
                
                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer/card/remove", body);

                var stringResponse = await response.Content.ReadAsStringAsync();

                _logger.Debug($"DeleteCardFromCustomer, response => code:{response.StatusCode}, content:{stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    throw new CloudApiException(error);
                }

                var r = JsonConvert.DeserializeObject<EmptyResponse>(stringResponse);

                return r;
            }
        }


        public async Task<CustomerInfo> SearchCustomerByTrack(string organizationId, string cardTrack)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                SearchCustomerRequest request = new SearchCustomerRequest() { OrganizationId = organizationId, CardTrack = cardTrack};
                var requestString = JsonConvert.SerializeObject(request);
                _logger.Debug($"SearchCustomerByTrack, request => {requestString}");


                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer/info", body);
                var stringResponse = await response.Content.ReadAsStringAsync();

                _logger.Debug($"SearchCustomerByTrack, response => code:{response.StatusCode}, content:{stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                   var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                   throw new CloudApiException(error);
                }

                var r = JsonConvert.DeserializeObject<CustomerInfo>(stringResponse);
                return r;
            }
        }


        public async Task<CustomerInfo> SearchCustomerByPhone(string organizationId, string phone)
        {
            await CheckLogin();

            using (HttpClient client = new HttpClient())
            {
                SearchCustomerByPhoneRequest request = new SearchCustomerByPhoneRequest() { OrganizationId = organizationId, Phone = phone };
                var requestString = JsonConvert.SerializeObject(request);
                _logger.Debug($"SearchCustomerByPhone, request => {requestString}");


                HttpContent body = new StringContent(requestString, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessTokenResponse.Token}");
                var response = await client.PostAsync($"{_serviceUrl}/api/1/loyalty/iiko/customer/info", body);
                var stringResponse = await response.Content.ReadAsStringAsync();

                _logger.Debug($"SearchCustomerByPhone, response => code:{response.StatusCode}, content:{stringResponse}");

                if (response.IsSuccessStatusCode == false)
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    throw new CloudApiException(error);
                }

                var r = JsonConvert.DeserializeObject<CustomerInfo>(stringResponse);
                return r;
            }
        }


        private async Task CheckLogin()
        {
            if (_accessTokenResponse == null || (DateTime.Now - _accessTokenResponse.TokenDateTime).TotalMinutes >= 10)
            {
                await Login();
            }
        }
    }
}
