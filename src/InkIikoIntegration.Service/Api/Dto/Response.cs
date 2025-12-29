using Newtonsoft.Json;

namespace InkIikoIntegration.Service.Api.Dto
{

    [JsonObject()]
    public class Response
    {
        public bool Success { get; set; }
        public string Error { get; set; }

        public static Response FaultResponse(string error)
        {
            return new Response() { Error = error };
        }
    }


    [JsonObject()]
    public class Response<TObject> : Response
    {
        public TObject Data { get; set; }
    }
}
