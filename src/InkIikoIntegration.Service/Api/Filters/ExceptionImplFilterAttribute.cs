
using System.Net;
using System.Net.Http;

using System.Web.Http.Filters;
using System.Web.Http;
using InkIikoIntegration.Service.Exceptions;
using log4net;

namespace InkIikoIntegration.Service.Api.Filters
{
    public class ExceptionImplFilterAttribute : ExceptionFilterAttribute
    {
        private ILog _logger;
        public ExceptionImplFilterAttribute()
        {
            _logger = LogManager.GetLogger(GetType());
        }

        public override void OnException(HttpActionExecutedContext context)
        {
            
            HttpError error;

            if (context.Exception is HttpResponseException httpResponseException)
            {
                return;
            }

            if (context.Exception is BadRequestApiException badRequestException)
            {
                _logger.Error(badRequestException);
                error = new HttpError(badRequestException.Message) { MessageDetail = badRequestException.MessageDetail };
                error.Add("ErrorCode", -1);
                throw new HttpResponseException(context.Request.CreateErrorResponse(HttpStatusCode.BadRequest, error));
            }


            error = new HttpError("Внутренняя ошибка сервиса.") { MessageDetail = $"{context.Exception.Message}" };
            error.Add("ErrorCode", -1);
            _logger.Error(context.Exception);
            throw new HttpResponseException(context.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, error));
        }
    }
}
