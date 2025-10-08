using Azure;
using Azure.Data.Tables;
using AzureTableStorageMVC.Models;

namespace AzureTableStorageMVC.Services
{
    public class TableService : ITableService
    {
        private readonly TableServiceClient _tableServiceClient;
        private readonly TableClient _tableClient;
        private const string TableName = "Customers";

        public TableService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureTableStorage");
            _tableServiceClient = new TableServiceClient(connectionString);
            _tableClient = _tableServiceClient.GetTableClient(TableName);

            // Create table if it doesn't exist
            _tableClient.CreateIfNotExists();
        }

        public async Task<List<CustomerEntity>> GetCustomersAsync()
        {
            var customers = new List<CustomerEntity>();

            await foreach (var customer in _tableClient.QueryAsync<CustomerEntity>())
            {
                customers.Add(customer);
            }

            return customers;
        }

        public async Task<CustomerEntity?> GetCustomerAsync(string partitionKey, string rowKey)
        {
            try
            {
                var response = await _tableClient.GetEntityAsync<CustomerEntity>(partitionKey, rowKey);
                return response.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task<CustomerEntity> AddCustomerAsync(Customer customer)
        {
            var entity = new CustomerEntity(customer);
            await _tableClient.AddEntityAsync(entity);
            return entity;
        }

        public async Task<CustomerEntity> UpdateCustomerAsync(Customer customer)
        {
            var entity = new CustomerEntity(customer);
            await _tableClient.UpdateEntityAsync(entity, ETag.All, TableUpdateMode.Replace);
            return entity;
        }

        public async Task DeleteCustomerAsync(string partitionKey, string rowKey)
        {
            await _tableClient.DeleteEntityAsync(partitionKey, rowKey);
        }
    }
}