using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DogsHouseService.Controllers;
using DogsHouseService.Data;       
using DogsHouseService.Models;     
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DogsHouseService.Tests
{
    public class DogsControllerTests
    {
        private DogsContext CreateInMemoryContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<DogsContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var context = new DogsContext(options);

            //initial test data (neo, jessy)
            if (!context.Dogs.Any())
            {
                context.Dogs.AddRange(new[]
                {
                    new Dog { Name = "Neo", Color = "red & amber", TailLength = 22, Weight = 32 },
                    new Dog { Name = "Jessy", Color = "black & white", TailLength = 7, Weight = 14 }
                });
                context.SaveChanges();
            }

            return context;
        }

        [Fact]
        public async Task GetDogs_Default_ReturnsAll()
        {
            
            using var context = CreateInMemoryContext("GetDogs_Default_ReturnsAll");
            var controller = new DogsController(context);

            
            var actionResult = await controller.GetDogs(null, null, pageNumber: 2, pageSize: 10);
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var dogs = Assert.IsAssignableFrom<IEnumerable<Dog>>(okResult.Value);

            
            Assert.NotNull(dogs);
            Assert.Equal(2, dogs.Count()); // should contain 2 dogs (neo, jessy)
        }

        [Fact]
        public async Task GetDogs_SortByWeight_Desc_ReturnsSorted()
        {
            // Arrange
            using var context = CreateInMemoryContext("GetDogs_SortByWeight_Desc");
            // add another dog to check sorting
            context.Dogs.Add(new Dog { Name = "Heavy", Color = "brown", TailLength = 10, Weight = 100 });
            context.SaveChanges();

            var controller = new DogsController(context);

            
            var actionResult = await controller.GetDogs(attribute: "weight", order: "desc", pageNumber: 1, pageSize: 10);
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var dogs = Assert.IsAssignableFrom<IEnumerable<Dog>>(okResult.Value);

            
            var first = dogs.First();
            Assert.Equal("Heavy", first.Name);
        }

        [Fact]
        public async Task GetDogs_Pagination_Works()
        {
           
            using var context = CreateInMemoryContext("GetDogs_Pagination");
            // add some elements to create a page
            for (int i = 0; i < 15; i++)
            {
                context.Dogs.Add(new Dog { Name = "Dog" + i, Color = "c", TailLength = i, Weight = i });
            }
            context.SaveChanges();

            var controller = new DogsController(context);

            
            var actionResult = await controller.GetDogs(null, null, pageNumber: 2, pageSize: 10);
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var dogs = Assert.IsAssignableFrom<IEnumerable<Dog>>(okResult.Value);

            
            Assert.True(dogs.Count() > 0);
            Assert.True(dogs.Count() <= 10);
        }
    }
}
