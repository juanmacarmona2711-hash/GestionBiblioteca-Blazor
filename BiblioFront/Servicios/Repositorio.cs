using System.Text;
using System.Text.Json;

namespace BiblioFront.Servicios
{
    public class Repositorio : IRepositorio
    {
        private readonly HttpClient _httpClient;
        private JsonSerializerOptions _opts => new() { PropertyNameCaseInsensitive = true };

        public Repositorio(HttpClient httpClient) => _httpClient = httpClient;

        private async Task VerificarRespuesta(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var mensaje = await response.Content.ReadAsStringAsync();
                throw new Exception(string.IsNullOrWhiteSpace(mensaje)
                    ? $"Error {(int)response.StatusCode}: {response.ReasonPhrase}"
                    : mensaje);
            }
        }

        public async Task<T> GetAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            await VerificarRespuesta(response);
            return JsonSerializer.Deserialize<T>(await response.Content.ReadAsStringAsync(), _opts)!;
        }

        public async Task<T> GetByIdAsync<T>(string url, int id)
        {
            var response = await _httpClient.GetAsync($"{url}/{id}");
            await VerificarRespuesta(response);
            return JsonSerializer.Deserialize<T>(await response.Content.ReadAsStringAsync(), _opts)!;
        }

        public async Task<object> PostAsync<T>(string url, T model)
        {
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            await VerificarRespuesta(response);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<object> PutAsync<T>(string url, T model)
        {
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            await VerificarRespuesta(response);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<object> DeleteAsync(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            await VerificarRespuesta(response);
            return await response.Content.ReadAsStringAsync();
        }
    }
}