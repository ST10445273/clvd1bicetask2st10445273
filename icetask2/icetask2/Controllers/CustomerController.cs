using Microsoft.AspNetCore.Mvc;
using AzureTableStorageMVC.Models;
using AzureTableStorageMVC.Services;

namespace AzureTableStorageMVC.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ITableService _tableService;

        public CustomersController(ITableService tableService)
        {
            _tableService = tableService;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var customers = await _tableService.GetCustomersAsync();
            var customerModels = customers.Select(c => new Customer
            {
                PartitionKey = c.PartitionKey,
                RowKey = c.RowKey,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Company = c.Company
            }).ToList();

            return View(customerModels);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                await _tableService.AddCustomerAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
            {
                return NotFound();
            }

            var customerEntity = await _tableService.GetCustomerAsync(partitionKey, rowKey);
            if (customerEntity == null)
            {
                return NotFound();
            }

            var customer = new Customer
            {
                PartitionKey = customerEntity.PartitionKey,
                RowKey = customerEntity.RowKey,
                Name = customerEntity.Name,
                Email = customerEntity.Email,
                Phone = customerEntity.Phone,
                Company = customerEntity.Company
            };

            return View(customer);
        }

        // POST: Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string partitionKey, string rowKey, Customer customer)
        {
            if (partitionKey != customer.PartitionKey || rowKey != customer.RowKey)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _tableService.UpdateCustomerAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            await _tableService.DeleteCustomerAsync(partitionKey, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
}