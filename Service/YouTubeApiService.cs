using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HttpUtility.Service
{
    public class YouTubeApiService : IHttpRequest
    {
        private readonly TimeSpan timeSpan = TimeSpan.FromSeconds(90);
        private string _baseUrl = "";
        private HttpClient _httpClient;

        public string BaseUrl { set => _baseUrl = NormalizeBaseUrl(value); }
        public string Token { get; set; } = "";

        // POST
        public async Task<string> PostAsync(string url, object input)
        {
            EnsureHttpClientCreated();
            var response = await _httpClient.PostAsJsonAsync(url, input);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<TResult> PostAsync<TResult>(string url, object input, Dictionary<string, string> urlParam = null)
        {
            if (urlParam != null) url = AttachUrlParam(url, urlParam);
                
            var response = await PostAsync(url, input);
            return JsonConvert.DeserializeObject<TResult>(response);
        }
        public Task<TResult> PostAsync<TResult>(string url, MultipartFormDataContent input, Dictionary<string, string> urlParam = null)
        {
            throw new NotImplementedException();
        }

        // GET
        public async Task<string> GetAsync(string url)
        {
            EnsureHttpClientCreated();
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<T> GetAsync<T>(string url, Dictionary<string, string> urlParam)
        {
            if (urlParam != null) url = AttachUrlParam(url, urlParam);
            var response = await GetAsync(url);
            return JsonConvert.DeserializeObject<T>(response);
        }

        // PUT
        public async Task<string> PutAsync(string url, object input)
        {
            EnsureHttpClientCreated();
            var response = await _httpClient.PutAsJsonAsync(url, input);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<TResult> PutAsync<TResult>(string url, object input, Dictionary<string, string> urlParam = null)
        {
            if (urlParam != null) url = AttachUrlParam(url, urlParam);
            var response = await PutAsync(url, input);
            return JsonConvert.DeserializeObject<TResult>(response);
        }


        // DELETE
        public async Task<string> DeleteAsync(string url)
        {
            EnsureHttpClientCreated();
            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
            return response.Content.ToString();
        }









        private void EnsureHttpClientCreated()
        {
            if (_httpClient == null)
            {
                _httpClient = new HttpClient();
                CreateHttpClient();
            }

            if (_httpClient.BaseAddress.ToString() != _baseUrl)
            {
                CreateHttpClient();
            }
        }
        private void CreateHttpClient()
        {
            if (!string.IsNullOrWhiteSpace(_baseUrl))
            {
                _httpClient.BaseAddress = new Uri(_baseUrl);
            }

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
        }
        private string AttachUrlParam(string url, Dictionary<string, string> urlParams)
        {
            url += "?";
            string pars = string.Join("&", urlParams.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
            return $"{_baseUrl}{url}{pars}";
        }
        private static string NormalizeBaseUrl(string url)
        {
            return url.EndsWith("/") ? url : url + "/";
        }

        // ============================================================================================
        // ============================================================================================
        // ============================================================================================


        // 統一處理 POST/PUT
        //public async Task<T> PostAsync<T, TBody>(string endpoint, TBody body, string token)
        //{
        //    _httpClient.DefaultRequestHeaders.Authorization =
        //        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        //    var response = await _httpClient.PostAsJsonAsync(endpoint, body);
        //    response.EnsureSuccessStatusCode();
        //    return await response.Content.ReadFromJsonAsync<T>();
        //}

        // 針對不需要 Body 且沒有回傳資料的 POST (例如：按讚)
        //public async Task<HttpResponseMessage> PostAsync<TBody>(string endpoint, TBody body,string token)
        //{
        //    _httpClient.DefaultRequestHeaders.Authorization =
        //        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        //    var response = await _httpClient.PostAsJsonAsync(endpoint, body);
        //    string res = await response.Content.ReadAsStringAsync();
        //    Console.WriteLine(res);
        //    //response.EnsureSuccessStatusCode();
        //    return response;
        //}

        //public async Task<T> PutAsync<T, TBody>(string endpoint, TBody body)
        //{
        //    _httpClient.DefaultRequestHeaders.Authorization =
        //        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);

        //    var response = await _httpClient.PutAsJsonAsync(endpoint, body);
        //    response.EnsureSuccessStatusCode();
        //    return await response.Content.ReadFromJsonAsync<T>();
        //}
        //public async Task<HttpResponseMessage> PutAsync<TBody>(string endpoint, TBody body, string token)
        //{
        //    _httpClient.DefaultRequestHeaders.Authorization =
        //        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        //    HttpResponseMessage response = await _httpClient.PutAsJsonAsync(endpoint, body);
        //    // response.EnsureSuccessStatusCode();
        //    string res = await response.Content.ReadAsStringAsync();
        //    Console.WriteLine(res);
        //    return response;
        //}

        //public async Task DeleteAsync(string endpoint, string token)
        //{
        //    _httpClient.DefaultRequestHeaders.Authorization =
        //        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        //    var response = await _httpClient.DeleteAsync(endpoint);

        //    response.EnsureSuccessStatusCode();
        //}



        // IHttpRequest



        public Task<TResult> PatchAsync<TResult>(string url, MultipartFormDataContent input, Dictionary<string, string> urlParam = null)
        {
            throw new NotImplementedException();
        }

        public Task<TResult> PatchAsync<TResult>(string url, object input, Dictionary<string, string> urlParam = null)
        {
            throw new NotImplementedException();
        }



        public Task<string> PutAsync(string url, HttpContent content)
        {
            throw new NotImplementedException();
        }

    }
}
