using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PartsHub.Catalog.Tests
{
    public class ProductsTests(WebApplicationFactory<Program> factory)
        : IClassFixture<WebApplicationFactory<Program>>
    {
        [Theory]
        [InlineData("/products/1", HttpStatusCode.OK)]
        [InlineData("/products/999", HttpStatusCode.NotFound)]
        public async Task Get_product_returns_expected_status(string url, HttpStatusCode expected)
        {
            var client = factory.CreateClient();

            var response = await client.GetAsync(url);

            Assert.Equal(expected, response.StatusCode);
        }
    }
}
