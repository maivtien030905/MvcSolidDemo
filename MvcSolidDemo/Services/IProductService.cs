using MvcSolidDemo.Models;
using System.Collections.Generic;

namespace MvcSolidDemo.Services
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
    }
}