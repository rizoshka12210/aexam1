public interface IOrderService
{
    void AddOrder(Orders orders);
    List<Orders> GetAllOrders();
    Orders GetOrderById(int id);
    void UpdateOrder(Orders orders);
    void DeleteOrder(int id);
    
}