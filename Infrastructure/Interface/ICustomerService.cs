public interface ICustomerService
{
    void AddCustomer(Customers customer);
    List<Customers> GetAllCustomers();
    Customers GetCustomerById(int id);
    void UpdateCustomer(Customers customer);
    void DeleteCustomer(int id);
}