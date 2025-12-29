using System.Collections.Generic;
using System.Configuration;


namespace InkIikoIntegration.Core.Configuration
{
    public class CustomerLoadPointCollection : ConfigurationElementCollection, IEnumerable<CustomerLoadPointConfigurationElement>
    {
        public CustomerLoadPointConfigurationElement this[int index]
        {
            get { return (CustomerLoadPointConfigurationElement)BaseGet(index); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new CustomerLoadPointConfigurationElement();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((CustomerLoadPointConfigurationElement)element).Order;
        }

        public void Add(CustomerLoadPointConfigurationElement element)
        {
            BaseAdd(element);
        }

        public void Clear()
        {
            BaseClear();
        }

        public IEnumerator<CustomerLoadPointConfigurationElement> GetEnumerator()
        {
            foreach (var key in this.BaseGetAllKeys())
            {
                yield return (CustomerLoadPointConfigurationElement)BaseGet(key);
            }
        }
    }
}
