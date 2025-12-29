using System.Collections.Specialized;
using System.Linq;

namespace InkIikoIntegration.Core.Configuration
{
    public class ServiceConfiguration
    {

        private static string OrganizationOgrnKey = "organization-ogrn";
        private static string CrmApiUrlKey = "crm-api-url";
        private static string CrmApiUserNameKey = "crm-api-username";
        private static string CrmApiPasswordKey = "crm-api-password";

        private static string CloudApiUrlKey = "cloud-api-url";
        private static string ServiceApiUrlKey = "service-api-url";
        private static string CloudApiKeyKey = "cloud-api-key";
        private static string OrganizationIdKey = "organization-id";
        private static string ProgramIdKey = "program-id";
        private static string GuestCategoryIdKey = "guest-category-id";
        private static string DismissCategoryIdKey = "dismiss-category-id";

        private static string FtpUrlKey = "ftp-url";
        private static string FtpLoginKey = "ftp-login";
        private static string FtpPasswordKey = "ftp-password";


        private static string DishCategory0Key = "dish-category0";
        private static string DishCategory1Key = "dish-category1";

        public ServiceConfiguration(NameValueCollection collection)
        {

            if (collection.AllKeys.Contains(OrganizationOgrnKey))
            {
                OrganizationOgrn = collection[OrganizationOgrnKey];
            }

            if (collection.AllKeys.Contains(CrmApiUrlKey))
            {
                CrmApiUrl = collection[CrmApiUrlKey];
            }

            if (collection.AllKeys.Contains(CrmApiUserNameKey))
            {
                CrmApiUserName = collection[CrmApiUserNameKey];
            }

            if (collection.AllKeys.Contains(CrmApiPasswordKey))
            {
                CrmApiPassword = collection[CrmApiPasswordKey];
            }

            if (collection.AllKeys.Contains(CloudApiUrlKey))
            {
                CloudApiUrl = collection[CloudApiUrlKey];
            }

            if (collection.AllKeys.Contains(ServiceApiUrlKey))
            {
                ServiceApiUrl = collection[ServiceApiUrlKey];
            }

            if (collection.AllKeys.Contains(CloudApiKeyKey))
            {
                CloudApiKey = collection[CloudApiKeyKey];
            }

            if (collection.AllKeys.Contains(OrganizationIdKey))
            {
                OrganizationId = collection[OrganizationIdKey];
            }
            
            if (collection.AllKeys.Contains(ProgramIdKey))
            {
                ProgramId = collection[ProgramIdKey];
            }
            
            if (collection.AllKeys.Contains(GuestCategoryIdKey))
            {
                GuestCategoryId = collection[GuestCategoryIdKey];
            }

            if (collection.AllKeys.Contains(DismissCategoryIdKey))
            {
                DismissCategoryId = collection[DismissCategoryIdKey];
            }

            if (collection.AllKeys.Contains(FtpUrlKey))
            {
                FtpUrl = collection[FtpUrlKey];
            }
            
            if (collection.AllKeys.Contains(FtpLoginKey))
            {
                FtpLogin = collection[FtpLoginKey];
            }
            
            if (collection.AllKeys.Contains(FtpPasswordKey))
            {
                FtpPassword = collection[FtpPasswordKey];
            }

            if (collection.AllKeys.Contains(DishCategory0Key))
            {
                DishCategory0 = collection[DishCategory0Key];
            }

            if (collection.AllKeys.Contains(DishCategory1Key))
            {
                DishCategory1 = collection[DishCategory1Key];
            }
        }

        public string OrganizationOgrn { get; set; }

        public string CrmApiUrl { get; set; }
        public string CrmApiUserName { get; set; }
        public string CrmApiPassword { get; set; }
        public string ServiceApiUrl { get; }
        public string CloudApiUrl { get; }
        public string CloudApiKey { get; }
        public string OrganizationId { get; }
        public string ProgramId { get; }
        public string GuestCategoryId { get; }
        public string DismissCategoryId { get; }

        public string FtpUrl { get; }
        public string FtpLogin { get; }
        public string FtpPassword { get; }
        public string DishCategory0 { get; }
        public string DishCategory1 { get; }
    }
}
