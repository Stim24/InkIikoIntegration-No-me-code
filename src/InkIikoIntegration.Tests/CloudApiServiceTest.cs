using InkIikoIntegration.Core.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace InkIikoIntegration.Tests
{
    [TestFixture]
    public class CloudApiServiceTest
    {
        private CloudApiService _service;

        [SetUp]
        public void SetUp()
        {
            _service = new CloudApiService(AssemblySetup.Configuration.CloudApiUrl, AssemblySetup.Configuration.CloudApiKey);
            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => { return true; };
        }

        [Test]
        public void GetOrganizationsTest()
        {
            var r = _service.GetOrganizations().Result;
            Assert.IsNotNull(r);
        }
    }
}
