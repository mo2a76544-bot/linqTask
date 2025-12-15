namespace linqTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
           BikeStores524Context db = new BikeStores524Context();
            
            
            var q1 = db.Customers
                 .Select(c => new { c.FirstName, c.LastName, c.Email });



            var q2 = db.Orders
                 .Where(o => o.StaffId == 3);



            var q3 = db.Products
                 .Where(p => p.Category.CategoryName == "Mountain Bikes");



            var q4 = db.Orders
                .GroupBy(o => o.StoreId)
                .Select(g => new { StoreId = g.Key, TotalOrders = g.Count() });



            var q5 = db.Orders
                .Where(o => o.ShippedDate == null);



            var q6 = db.Customers
                .Select(c => new
                 {
                     FullName = c.FirstName + " " + c.LastName,
                     OrdersCount = c.Orders.Count()
                 });



            var q7 = db.Products
                .Where(p => !p.OrderItems.Any());



            var q8 = db.Stocks
                .Where(s => s.Quantity < 5)
                .Select(s => s.Product)
                .Distinct();




            var q9 = db.Products.FirstOrDefault();




            var q10 = db.Products
                 .Where(p => p.ModelYear == 2022);




            var q11 = db.Products
                .Select(p => new
                 {
                     p.ProductName,
                     TimesOrdered = p.OrderItems.Count()
                 });




            var q12 = db.Products
                 .Count(p => p.CategoryId == 1);




            var q13 = db.Products
                 .Average(p => p.ListPrice);




            var q14 = db.Products
                 .FirstOrDefault(p => p.ProductId == 10);




            var q15 = db.OrderItems
                 .Where(oi => oi.Quantity > 3)
                 .Select(oi => oi.Product)
                 .Distinct();




            var q16 = db.Staffs
               .Select(s => new
                {
                   FullName = s.FirstName + " " + s.LastName,
                   OrdersCount = s.Orders.Count()
                });




            var q17 = db.Staffs
                .Where(s => s.Active)
                .Select(s => new { s.FirstName, s.LastName, s.Phone });





            var q18 = db.Products
               .Select(p => new
                   {
                     p.ProductName,
                     Brand = p.Brand.BrandName,
                     Category = p.Category.CategoryName
                   });




            var q19 = db.Orders
                 .Where(o => o.OrderStatus == 4);





            var q20 = db.Products
                .Select(p => new
                 {
                    p.ProductName,
                    TotalSold = p.OrderItems.Sum(oi => oi.Quantity)
                 });



        }
    }
}
