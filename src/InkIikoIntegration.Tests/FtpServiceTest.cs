using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InkIikoIntegration.Core.Configuration;
using InkIikoIntegration.Core.Services;

namespace InkIikoIntegration.Tests
{
    [TestFixture]
    public class FtpServiceTest
    {
        private FtpService _service;
        
        [SetUp]
        public void SetUp()
        {
            _service = new FtpService(AssemblySetup.Configuration);
        }

        [Test]
        public void GetCustomersTest()
        {
            var file = _service.DownloadCustomers();
            Assert.NotNull(file);
            //var file = service.DeserializeFile("TS_IDS_2_1023801010970.xml");
            
            //Assert.GreaterOrEqual(file.Employees.Count, 1);
        }
    }
}
