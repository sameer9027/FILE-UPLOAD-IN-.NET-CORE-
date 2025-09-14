using CFFILEUPLOAD.Data;
using CFFILEUPLOAD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CFFILEUPLOAD.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductsDbContext context;
        //server access
        private readonly IWebHostEnvironment env;
        public ProductController(ProductsDbContext context, IWebHostEnvironment env)
        {
            this.env = env;
            this.context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> Products = await context.Products.ToListAsync();

            return View(Products);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(VMProduct VP)
        {
            if (ModelState.IsValid)
            {
                if (VP.ImgName != null)
                { //Generates new unique name
                    string NewName = Guid.NewGuid().ToString() + "_" + VP.ImgName.FileName;
                    //setting path on server not because we will not knwo the server wwwroot directory
                    string wpath = Path.Combine(env.WebRootPath, "MyProdImage");


                    string imagepath = Path.Combine(wpath, NewName);

                    //To upload
                    VP.ImgName.CopyTo(new FileStream(imagepath, FileMode.Create));
                    Product P = new Product();
                    P.NAME = VP.NAME;
                    P.ImgName = NewName;
                    P.BRAND = VP.BRAND;

                    await context.Products.AddAsync(P);
                    context.SaveChanges();
                    TempData["message"] = "Image Uploaded";
                    return RedirectToAction("Index");

                }
            }

            ViewData["message"] = "Please check you Info";
            return View(VP);
        }
    }

}
