using BlackPeacock.Shared.Models;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using System.Security.Claims;

namespace BlackPeacock.Client.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly HttpClient _http;

        public CustomAuthStateProvider(HttpClient http)
        {
            _http = http;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                // Check if server session is active
                var user = await _http.GetStringAsync("api/admin/user");
                var identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user)
                }, "serverauth");
                return new AuthenticationState(new ClaimsPrincipal(identity));
            }
            catch
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }
        }

        public async Task Login(LoginModel model)
        {
            var result = await _http.PostAsJsonAsync("api/admin/login", model);
            if (result.IsSuccessStatusCode)
            {
                NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
            }
        }

        public async Task Logout()
        {
            await _http.PostAsync("api/admin/logout", null);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}