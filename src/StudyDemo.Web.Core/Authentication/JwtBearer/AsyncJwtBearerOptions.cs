using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace StudyDemo.Web.Authentication.JwtBearer
{
    public class AsyncJwtBearerOptions : JwtBearerOptions
    {
        public readonly List<IAsyncSecurityTokenValidator> AsyncSecurityTokenValidators;
        
        private readonly StudyDemoAsyncJwtSecurityTokenHandler _defaultAsyncHandler = new StudyDemoAsyncJwtSecurityTokenHandler();

        public AsyncJwtBearerOptions()
        {
            AsyncSecurityTokenValidators = new List<IAsyncSecurityTokenValidator>() {_defaultAsyncHandler};
        }
    }

}
