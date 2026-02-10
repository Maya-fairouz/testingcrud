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
            ViewData["ProductId"] = product.Id;
            ViewData["ImageFileName"] = product.ImageFileName;
            ViewData["CreatedAt"] = product.CreatedAt.ToString("yyyy/MM/dd");
            return View(productDto);

        }

        [HttpPost]
        public IActionResult Edit(int id, ProductDto productDto)
        {

            var product = context.Products.Find(id);
            if (product == null) return RedirectToAction("Index", "Products");
            if (!ModelState.IsValid)
            {
                ViewData["ProductId"] = product.Id;
                ViewData["ImageFileName"] = product.ImageFileName;
                ViewData["CreatedAt"] = product.CreatedAt.ToString("yyyy/MM/dd");
                return View(productDto);
            }
//update the image 
            string newFileName = product.ImageFileName;
            if(productDto.ImageFileName != null){
                newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                newFileName += Path.GetExtension(productDto.ImageFileName.FileName);

                string imageFullPath = environment.WebRootPath + "/products/" + newFileName;
                using (var stream = System.IO.File.Create(imageFullPath)) 
                {
                    productDto.ImageFileName.CopyTo(stream);
                }

                //Delete the old image
                string oldImageFullPath = environment.WebRootPath + "/products/" + product.ImageFileName;
                System.IO.File.Delete(oldImageFullPath);


            }

            //update the data
            product.Name = productDto.Name;
            product.Brand = productDto.Brand;
            product.Category = productDto.Category;
            product.Price = productDto.Price;
            product.Description = productDto.Description;
            product.ImageFileName= newFileName;


            context.SaveChanges();
            return RedirectToAction("Index", "Products");


        }

        //[HttpDelete]
        public IActionResult Delete(int id)
        {
            var product = context.Products.Find(id);
            if (product == null) return RedirectToAction("Index", "Products");

            string imageFullPath = environment.WebRootPath + "/products/" + product.ImageFileName;
            System.IO.File.Delete(imageFullPath);

            context.Products.Remove(product);
            context.SaveChanges();
            return RedirectToAction("Index", "Products");


        }

    }
}
