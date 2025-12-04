using Api_For_XUnit_Practice.Controllers;
using Api_For_XUnit_Practice.Models;
using Api_For_XUnit_Practice.Repositories.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Api_For_XUnit_Practice.Test
{
    public class ProductsControllerTest
    {
        private readonly Mock<IRepository<Product>> _mock;
        private readonly ProductsController controller;

        public ProductsControllerTest()
        {
            
        }
    }
}
