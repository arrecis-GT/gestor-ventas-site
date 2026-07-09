using GestorVentasSite.Models;

namespace GestorVentasSite.Services
{
    public interface IApiService
    {
        Task<IEnumerable<ProductoDto>> ObtenerProductos();
    }
    public class ApiService: IApiService
    {
        private readonly HttpClient _httpClient;
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<ProductoDto>> ObtenerProductos()
        {
        
        return await _httpClient.GetFromJsonAsync<IEnumerable<ProductoDto>>("productos/ListarProductos")
                   ?? Enumerable.Empty<ProductoDto>();
        }

    }
}
