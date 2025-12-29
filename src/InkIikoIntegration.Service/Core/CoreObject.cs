using InkIikoIntegration.Service.Api;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http.Owin;
using InkIikoIntegration.Core.Configuration;
using InkIikoIntegration.Core.Services;
using log4net;
using log4net.Config;
using Unity;

using Microsoft.Owin.Hosting;
using InkIikoIntegration.Core.Serialization;
using InkIikoIntegration.Service.Services;

namespace InkIikoIntegration.Service.Core
{
    public class CoreObject : IDisposable
    {
        private bool _disposed;
        private static readonly object _syncDisposeObj = new object();
        private static readonly object _syncSingleton = new object();
        private static volatile CoreObject _coreObject;
        private IDisposable _api;
        private ILog _logger;
        public static CoreObject Instance
        {
            get
            {
                if (_coreObject == null)
                {
                    lock (_syncSingleton)
                    {
                        if (_coreObject == null)
                        {
                            _coreObject = new CoreObject();
                        }
                    }
                }

                return _coreObject;
            }
        }

        public IUnityContainer Container { get; }
        public ServiceConfiguration ServiceConfiguration { get; }
        public void Initialize()
        {
            //XmlConfigurator.Configure();
            _logger = LogManager.GetLogger(typeof(CoreObject));
            
            string baseAddress = ServiceConfiguration.ServiceApiUrl;

            
            _api = WebApp.Start<ApiStartup>(url: baseAddress);
            _logger.Info($"Web API Service started => {baseAddress}");

            _workerService = Container.Resolve<JobWorkerService>();
            _workerService.Start();
        }


        private JobWorkerService _workerService;

        private CoreObject()
        {
            ServiceConfiguration = new ServiceConfiguration(ConfigurationManager.AppSettings);

            Container = new UnityContainer(); 
            RegisterTypes();
        }

        private void RegisterTypes()
        {
            Container.RegisterType<IHostBufferPolicySelector, OwinBufferPolicySelector>();

            CloudApiService service =
                new CloudApiService(ServiceConfiguration.CloudApiUrl, ServiceConfiguration.CloudApiKey);
            Container.RegisterInstance<CloudApiService>(service);

            Container.RegisterInstance<ISerializer>(new SerializerImpl(SerializationType.Xml) );
            Container.RegisterInstance<ServiceConfiguration>(ServiceConfiguration);
            
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            lock (_syncDisposeObj)
            {
                if (_disposed == false)
                {
                    if (disposing)
                    {
                        //TODO dispose managed resources
                    }
                    _disposed = true;
                }
            }
        }

        ~CoreObject()
        {
            Dispose(false);
        }

    }
}
