using DogsHouseService.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace DogsHouseService.Tests
{
    public class PingControllerTest
    {
        [Fact]
        public void Ping_ReturnsCorrectMessage()
        {
            var controller = new PingController();

            var result = controller.Get() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal("Dogshouseservice.Version1.0.1", result!.Value);
        }
    }
}