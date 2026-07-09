using GestorVentasSite.Models;

namespace GestorVentasSite.Services
{
    public interface IApiService
    {
        Task<IEnumerable<ProductoDto>> ObtenerProductos();
        Task<IEnumerable<VentaDto>> ObtenerVentas();
        Task<bool> RegistrarVenta(RegistrarVentaDto payload);
        Task<IEnumerable<ClienteDto>> ObtenerClientes();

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

        public async Task<IEnumerable<VentaDto>> ObtenerVentas()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<VentaDto>>("ventas/ListarVentas")
                       ?? Enumerable.Empty<VentaDto>();
        }

        public async Task<bool> RegistrarVenta(RegistrarVentaDto payload)
        {
            var response = await _httpClient.PostAsJsonAsync("ventas/RegistrarVenta", payload);
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<ClienteDto>> ObtenerClientes()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ClienteDto>>("clientes/ListarClientes")
                       ?? Enumerable.Empty<ClienteDto>();
        }

    }
}
