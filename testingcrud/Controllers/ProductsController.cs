using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using testingcrud.Models;
using testingcrud.Services;

namespace testingcrud.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment environment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            this.context = context;
            this.environment = environment;
        }
        public IActionResult Index()
        {
            var products = context.Products.OrderByDescending(p=>p.Id).ToList();
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductDto productDto)
        {
            if(productDto.ImageFileName==null)
            {                
                ModelState.AddModelError("ImageFileName", "Image is required.");
            }

            if(!ModelState.IsValid)
            {
                return View(productDto);
            }
            //saving the image file 
            string newFileName = DateTime.Now.ToString("yyyMMddHHmmssfff");
            newFileName += Path.GetExtension(productDto.ImageFileName!.FileName);


            string imageFullPath = environment.WebRootPath + "/products/" + newFileName;
            using (var stream = System.IO.File.Create(imageFullPath))
            {
                productDto.ImageFileName.CopyTo(stream);
            }


            //saving to the db 

            //i must not save a dto directly when sending a data fromo a client , i convert it to an entity
            Product product = new Product()
            {
                Name=productDto.Name,
                Brand = productDto.Brand,
                Category = productDto.Category,
                Price =productDto.Price,
                Description = productDto.Description,
                ImageFileName = newFileName,
                CreatedAt =DateTime.Now,

            };

            context.Products.Add(product);
            context.SaveChanges();


                return RedirectToAction("Index", "Products");
        }

        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index", "Products");

            }

            var productDto = new ProductDto()
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Price = product.Price,
                Description = product.Description,
                //ImageFileName = newFileName,
                //CreatedAt = DateTime.Now,
            };

        }

    }
}
