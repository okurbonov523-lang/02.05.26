using Domain;
using Infrastructure;

var cs = new CustomerService();
var os = new OrderService();


var newcustomer = new Customers
{
    FullName = "Yahyo"
};
cs.AddAsync(newcustomer)

cs.DeleteAsync(3);
var asd =  cs.GetAllAsync();
foreach (var item in await asd)
{
    System.Console.WriteLine(item.FullName);
}
cs.GetByIdAsync(1);

var neworders = new Orders
{
    Amount = 11,
};
os.AddAsync(neworders);

os.DeleteAsync(1);

os.GetByIdAsync(3);


