namespace MvcSolidDemo.Services
{
    public class DefaultDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice;
    }
}