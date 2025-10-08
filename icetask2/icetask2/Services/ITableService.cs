using AzureTableStorageMVC.Models;

namespace AzureTableStorageMVC.Services
{
    public interface ITableService
    {
        Task<List<CustomerEntity>> GetCustomersAsync();
        Task<CustomerEntity?> GetCustomerAsync(string partitionKey, string rowKey);
        Task<CustomerEntity> AddCustomerAsync(Customer customer);
        Task<CustomerEntity> UpdateCustomerAsync(Customer customer);
        Task DeleteCustomerAsync(string partitionKey, string rowKey);
    }
}