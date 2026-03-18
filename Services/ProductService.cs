using VespQA.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace VespQA.Services
{
    public class ProductService
    {
        private HttpClient _httpClient;

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            var response = await _httpClient.GetStringAsync("https://fakestoreapi.com/products");
            var products = JsonConvert.DeserializeObject<List<Product>>(response);
            return products ?? new List<Product>();
        }

        public async Task<Product> GetProductAsync(int id)
        {
            var response = await _httpClient.GetStringAsync($"https://fakestoreapi.com/products/{id}");
            var products = JsonConvert.DeserializeObject<Product>(response);
            return products ?? new Product();
        }
    }
}
