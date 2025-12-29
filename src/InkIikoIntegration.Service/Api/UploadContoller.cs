using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;
using InkIikoIntegration.Core.Configuration;
using InkIikoIntegration.Core.IikoBack;
using InkIikoIntegration.Core.IikoBack.Dto;
using InkIikoIntegration.Core.Services;
using InkIikoIntegration.Core.Xml;
using log4net;

namespace InkIikoIntegration.Service.Api
{
    [RoutePrefix("api/upload")]
    [AllowAnonymous]
    public class UploadContoller: ApiController
    {
        private ServiceConfiguration _configuration;
        private RestoService _service;
        private FtpService _ftpService;
        private ILog _log;

        public UploadContoller(ServiceConfiguration configuration, RestoService service, FtpService ftpService)
        {
            _log = LogManager.GetLogger(typeof(UploadContoller));
            _configuration = configuration;
            _service = service;
            _ftpService = ftpService;
        }

       

        
       
    }
}
