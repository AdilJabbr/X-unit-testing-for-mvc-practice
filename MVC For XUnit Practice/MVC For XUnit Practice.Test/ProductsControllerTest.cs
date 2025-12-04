using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MVC_For_XUnit_Practice.Controllers;
using MVC_For_XUnit_Practice.Models;
using MVC_For_XUnit_Practice.Repositories.Interfaces;

namespace MVC_For_XUnit_Practice.Test
{
    public class ProductsControllerTest
    {
        private readonly Mock<IRepository<Product>> mockRepository;

        private readonly ProductsController controller;

        private List<Product> products;
        public ProductsControllerTest()
        {
            mockRepository = new Mock<IRepository<Product>>();
            controller = new ProductsController(mockRepository.Object);

            products = new List<Product>() { new Product { Id = 1, Name = "defter", Color = "white", Price = 5, Stock = 5 },
            new Product { Id = 2, Name = "kitab", Color = "red", Price = 6, Stock = 6 },
            new Product { Id = 3, Name = "qelem", Color = "blue", Price = 4, Stock = 4 }};
        }

        [Fact]
        public async void Index_ActionExecutes_ReturnView()
        {
            var result = await controller.Index();

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public async void Index_ActionExecutes_ReturnProductList()
        {
            mockRepository.Setup(r => r.GetAll()).ReturnsAsync(products);

            var result = await controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);

            var productList = Assert.IsAssignableFrom<IEnumerable<Product>>
                (viewResult.Model);
            Assert.Equal(3, productList.Count());
        }

        [Fact]
        public async void Details_IdIsNull_ReturnedRedirectToAction()
        {
            var result = await controller.Details(null);
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }
        //detail 1 testi

        [Fact]
        public async void Details_InValid_ReturnNotFound()
        {
            Product product = null;
            mockRepository.Setup(i => i.GetById(0)).ReturnsAsync(product);

            var result = controller.Details(0);

            var redirect = Assert.IsType<NotFoundResult>(result);

            Assert.Equal<int>(404, redirect.StatusCode);
        }

        [Theory]
        [InlineData(1)]
        public async void Details_ValidId_ReturnProduct(int productId)
        {
            Product product = products.First(x => x.Id == productId);
            mockRepository.Setup(r => r.GetById(productId)).ReturnsAsync(product);
            var result = await controller.Details(productId);
            var viewResult = Assert.IsType<ViewResult>(result);
            var resultProduct = Assert.IsAssignableFrom<Product>(viewResult.Model);

            Assert.Equal(product.Id, resultProduct.Id);
            Assert.Equal(product.Name, resultProduct.Name);
        }

        [Fact]
        public void Create_ActionExecutes_ReturnView()
        {
            var result = controller.Create();

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public async void CreatePost_InValidModelState_ReturnView()
        {
            controller.ModelState.AddModelError("Name", "Name alani gereklidir");

            var result = await controller.Create(products.First());
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<Product>(viewResult.Model);
        }

        [Fact]
        public async void CreatePost_ValidModelState_ReturnRedirectToIndexAction()
        {
            var result = await controller.Create(products.First());
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async void CreatePost_ValidModelState_CreateExecute()
        {
            Product product = null;
            mockRepository.Setup(r => r.Create(It.IsAny<Product>()))
                .Callback<Product>(x => product = x);


            var result = await controller.Create(products.First());
            mockRepository.Verify(r => r.Create(It.IsAny<Product>()), Times.Once);
            Assert.Equal(products.First().Id, product.Id);
        }

        [Fact]
        public async void CreatePost_InValidModelState_NeverCreateExecute()
        {
            controller.ModelState.AddModelError("Name", "");
            var result = await controller.Create(products.First());
            mockRepository.Verify(r => r.Create(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async void Edit_IdIsNull_ReturnRedirectToIndexAction()
        {
            var result = await controller.Edit(null);
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        [Theory]
        [InlineData(4)]
        public async void Edit_IdInValid_ReturnNotFound(int id)
        {
            Product product = null;
            mockRepository.Setup(x => x.GetById(id)).ReturnsAsync(product);

            var result = await controller.Edit(id);

            var redirect = Assert.IsType<NotFoundResult>(result);
            Assert.Equal<int>(404, redirect.StatusCode);
        }

        [Theory]
        [InlineData(2)]
        public async void Edit_ActionExecutes_ReturnProduct(int id)
        {
            var product = products.First(x=>x.Id == id);
            mockRepository.Setup(r=>r.GetById(id)).ReturnsAsync(product);
            var result = await controller.Edit(id);
            var viewResult = Assert.IsType<ViewResult>(result);
            var resultProduct = Assert.IsAssignableFrom<Product>(viewResult.Model);
            Assert.Equal(product.Id, resultProduct.Id);
            Assert.Equal(product.Name, resultProduct.Name);

        }

        [Theory]
        [InlineData(3)]
        public void EditPost_IdIsNotEqualProduct_ReturnNotFound(int id)
        {
            var result = controller.Edit(6, products.First(x=>x.Id==id));
            var redirect = Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData(1)]
        public void EditPost_InValidModelState_ReturnView(int id)
        {
            controller.ModelState.AddModelError("Name", "");
            var result = controller.Edit(id, products.First(x => x.Id == id));
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<Product>(viewResult.Model);
        }

        [Theory]
        [InlineData(1)]
        public void EditPost_ValidModelState_ReturnRedirectToIndexAction(int id)
        {
            var result = controller.Edit(id, products.First(x => x.Id == id));
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index",redirect.ActionName);
        }

        [Theory]
        [InlineData(1)]
        public void EditPost_ValidModelState_UpdateMethodExecute(int id)
        {
            var product = products.First(x => x.Id ==id);
            mockRepository.Setup(r => r.Update(product));
            controller.Edit(id, product);
            mockRepository.Verify(r => r.Update(It.IsAny<Product>()),Times.Once);
        }

        [Fact]
        public async void Delete_IdIsNull_ReturnNotFound()
        {
            var result = await controller.Delete(null);
            Assert.IsType<NotFoundResult>(result);
        }


        [Theory]
        [InlineData(0)]
        public async void Delete_IdIsNotEqualProduct_ReturnNotFound(int id)
        {
            Product product = null;
            mockRepository.Setup(x =>x.GetById(id)).ReturnsAsync(product);
            var result = await controller.Delete(id);
            Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData(1)]
        public async void Delete_ActionExecute_ReturnProduct(int id)
        {
            var product = products.First(x => x.Id == id);
            mockRepository.Setup(r => r.GetById(id)).ReturnsAsync(product);
            var result = await controller.Delete(id);
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsAssignableFrom<Product>(viewResult.Model);
        }

        [Theory]
        [InlineData(1)]
        public async void DeleteConfirmed_ActionExecutes_ReturnRedirectToIndexAction(int id)
        {
            var result = await controller.DeleteConfirmed(id);

            Assert.IsType<RedirectToActionResult>(result);
        }

        [Theory]
        [InlineData(1)]
        public async void DeleteConfirmed_ActionExecutes_DeleteMethodExecute(int id )
        {
            var product = products.First(x => x.Id == id);

            mockRepository.Setup(repo => repo.Delete(product));

            await controller.DeleteConfirmed(id);

            mockRepository.Verify(repo => repo.Delete(It.IsAny<Product>()), Times.Once);
        }
    }
}
