using System.Configuration;

namespace InkIikoIntegration.Core.Configuration
{
    public class ServiceConfigurationSection : ConfigurationSection
    {
        private const string CustomerLoadPointsProperty = "customer-load-points";
        private const string ShiftReportLoadPointProperty = "shift-load-point";
        private const string LastCustomerCodeProperty = "last-customer-code";

        [ConfigurationProperty(CustomerLoadPointsProperty, IsDefaultCollection = false, IsRequired = false)]
        [ConfigurationCollection(typeof(CustomerLoadPointCollection),
            AddItemName = "add",
            ClearItemsName = "clear",
            RemoveItemName = "remove")]
        public CustomerLoadPointCollection CustomerLoadPoints
        {
            get { return (CustomerLoadPointCollection)base[CustomerLoadPointsProperty]; }
        }

        [ConfigurationProperty(ShiftReportLoadPointProperty, IsRequired = true)]
        public ShiftReportLoadPointConfigurationElement ShiftReportLoadPoint
        {
            get { return (ShiftReportLoadPointConfigurationElement)this[ShiftReportLoadPointProperty]; }
            set { this[ShiftReportLoadPointProperty] = value; }
        }

        [ConfigurationProperty(LastCustomerCodeProperty, IsRequired = false)]
        public string LastCustomerCode
        {
            get { return (string)this[LastCustomerCodeProperty]; }
            set { this[LastCustomerCodeProperty] = value; }
        }
    }
}
