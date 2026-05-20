namespace MvcSolidDemo.Services
{
    public class ClearanceDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice * 0.8;
    }
}