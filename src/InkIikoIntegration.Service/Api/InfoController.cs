using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using InkIikoIntegration.Core.Services;

namespace InkIikoIntegration.Service.Api
{
    [RoutePrefix("api/info")]
    [AllowAnonymous]

    public class InfoController : ApiController
    {
        private readonly CloudApiService _cloudApiService;

        public InfoController(CloudApiService cloudApiService)
        {
            _cloudApiService = cloudApiService;
        }

        [HttpGet]
        [Route("get-organizations")]
        public IHttpActionResult GetOrganizations()
        {
            var orgs = _cloudApiService.GetOrganizations().Result;
            return Ok(orgs.Organizations);
        }

        [HttpGet]
        [Route("get-programs")]
        public IHttpActionResult GetPrograms([FromUriAttribute] string organizationId)
        {
            var r = _cloudApiService.GetPrograms(organizationId).Result;
            return Ok(r.Programs);
        }

        [HttpGet]
        [Route("get-guest-categories")]
        public IHttpActionResult GetGiestCategories([FromUriAttribute] string organizationId)
        {
            var r = _cloudApiService.GetGuestCategories(organizationId).Result;
            return Ok(r.GuestCategories);
        }
    }
}
