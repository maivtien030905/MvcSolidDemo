namespace MvcSolidDemo.Services
{
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double originalPrice);
    }
}