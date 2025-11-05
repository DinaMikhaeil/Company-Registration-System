using System.Net.Http.Headers;

namespace FullStackMVC.Services
{
    

        public class AuthTokenHandler : DelegatingHandler
        {
            private readonly IHttpContextAccessor _httpAccessor;

            public AuthTokenHandler(IHttpContextAccessor httpAccessor)
            {
                _httpAccessor = httpAccessor;
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var token = _httpAccessor.HttpContext?.Session.GetString("AccessToken");

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                return await base.SendAsync(request, cancellationToken);
            }
        }
    }
