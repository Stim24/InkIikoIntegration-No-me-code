using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Formatters;
using System.Security;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;
using System.Xml.Serialization;
using InkIikoIntegration.Core.Configuration;
using InkIikoIntegration.Core.Extensions;
using InkIikoIntegration.Core.IikoBack;
using InkIikoIntegration.Core.IikoBack.Dto;
using InkIikoIntegration.Core.Services;
using InkIikoIntegration.Core.Services.Dto;
using InkIikoIntegration.Core.Xml;
using InkIikoIntegration.Service.Api.Dto;
using InkIikoIntegration.Service.Services;
using log4net;
using static InkIikoIntegration.Core.Xml.XmlCustomerFile;

namespace InkIikoIntegration.Service.Api
{
    [RoutePrefix("api/operation")]
    [AllowAnonymous]
    public class OperationController: ApiController
    {
        private readonly JobWorkerService _workerService;
        private readonly ILog _log;

        public OperationController(JobWorkerService workerService)
        {
            _log = LogManager.GetLogger(typeof(OperationController));
            _workerService = workerService;
        }

        [HttpGet]
        [Route("shift-transactions")]
        public async Task<IHttpActionResult> ShiftTransactions([FromUriAttribute] string from, [FromUriAttribute] string to)
        {

            try
            {
                DateTime fromDateTime = DateTime.Now;
                DateTime toDateTime = DateTime.Now;

                DateTime.TryParse(from, out fromDateTime);
                DateTime.TryParse(to, out toDateTime);
                var r = await _workerService.PopulateReportSummary(fromDateTime, toDateTime);

                return Ok(r);
            }
            catch (Exception e)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse((HttpStatusCode)500, new HttpError(e.ToString())));
            }
        }


        [HttpGet]
        [Route("transactions")]
        public async Task<IHttpActionResult> Transactions([FromUriAttribute] string from, [FromUriAttribute] string to)
        {

            try
            {
                DateTime fromDateTime = DateTime.Now;
                DateTime toDateTime = DateTime.Now;

                DateTime.TryParse(from, out fromDateTime);
                DateTime.TryParse(to, out toDateTime);
                var r = await _workerService.PopulateReport(fromDateTime, toDateTime);

                return Ok(r);
            }
            catch (Exception e)
            {
                return new ResponseMessageResult(
                    Request.CreateErrorResponse(
                        (HttpStatusCode)500,
                        new HttpError($"Ошибка выгрузки транзакций => {e}")
                    )
                );
            }
        }

        [HttpGet]
        [Route("customers")]
        public async Task<IHttpActionResult> Customers()
        {
            try
            {
                var sync = await _workerService.SyncCustomers();
                return Ok(sync);
            }
            catch (Exception e)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse((HttpStatusCode)500, new HttpError(e.ToString())));
            }
        }

        [HttpGet]
        [Route("customers-all")]
        public async Task<IHttpActionResult> CustomersAll()
        {
            try
            {
                var sync = await _workerService.SyncAllCustomers();
                return Ok(sync);
            }
            catch (Exception e)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse((HttpStatusCode)500, new HttpError(e.ToString())));
            }
        }


    }
}
