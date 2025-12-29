using InkIikoIntegration.Core.Configuration;
using log4net.Config;
using NUnit.Framework;
using System.Configuration;


namespace InkIikoIntegration.Tests
{
    [SetUpFixture]
    public class AssemblySetup
    {

        public static ServiceConfiguration Configuration { get; private set; }


        [OneTimeSetUp]
        public void Initialize()
        {
            XmlConfigurator.Configure();
            Configuration = new ServiceConfiguration(ConfigurationManager.AppSettings);

        }

        [OneTimeTearDown]
        public void Dispose()
        {
        }
    }
}
