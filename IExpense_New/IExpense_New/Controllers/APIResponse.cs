// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.APIResponse
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Controllers
{
    public class APIResponse
    {
        private Response _response = new Response();

        public Response response
        {
            get => this._response;
            set
            {
                this._response.isSuccess = value.isSuccess;
                this._response.data = value.data;
                this._response.error = value.error;
            }
        }

        public APIResponse()
        {
        }

        public APIResponse(object Data) => this.response = new Response()
        {
            isSuccess = true,
            data = Data,
            error = (Error)null
        };

        public APIResponse(string errorMessage)
        {
            Response response = new Response()
            {
                isSuccess = false,
                data = (object)null,
                error = new Error()
            };
            response.error.error_message = errorMessage;
            this.response = response;
        }

        public APIResponse(string errorMessage, string errorCode)
        {
            Response response = new Response()
            {
                isSuccess = false,
                data = (object)null,
                error = new Error()
            };
            response.error.error_code = errorCode;
            response.error.error_message = errorMessage;
            this.response = response;
        }
        public class Error
        {
            public string error_message { get; set; }

            public string error_code { get; set; }
        }
        public class Response
        {
            public bool isSuccess { get; set; }
            public object data { get; set; }
            public Error error { get; set; }
        }
    }
}
