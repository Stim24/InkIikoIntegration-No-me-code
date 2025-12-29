using System.Configuration;

namespace InkIikoIntegration.Core.Configuration
{
    public class CustomerLoadPointConfigurationElement : LoadPointConfigurationElementBase
    {
        public const string OrderProperty = "order";

        [ConfigurationProperty(OrderProperty, IsRequired = true, IsKey = true)]
        public int Order
        {
            get { return (int)this[OrderProperty]; }
            set { this[OrderProperty] = value; }
        }
    }
}
