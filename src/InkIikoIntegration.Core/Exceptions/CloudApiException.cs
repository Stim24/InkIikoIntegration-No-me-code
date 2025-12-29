using System;
using InkIikoIntegration.Core.Services.Dto;

namespace InkIikoIntegration.Core.Exceptions
{
    public class CloudApiException  : Exception
    {
        public CloudApiException(ErrorResponse errorResponse) : base($"{errorResponse.ErrorCode}, {errorResponse.Message}, {errorResponse.Description}")
        {
            ErrorResponse = errorResponse;
        }

        public ErrorResponse ErrorResponse { get; }
    }
}
