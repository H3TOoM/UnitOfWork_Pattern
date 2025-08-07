using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnitOfWork.Models;
using UnitOfWork.Repoistory.Base;

namespace UnitOfWork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public CustomerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();

            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            return Ok(customer);
        }


        [HttpPost]
        public async Task<IActionResult> Add(Customer customer)
        {
            await _unitOfWork.Customers.Add(customer);

            await _unitOfWork.SaveChangesAsync();

            return Ok(customer);
        }


        [HttpPut]
        public async Task<IActionResult> Update(Customer customer)
        {
            await _unitOfWork.Customers.UpdateAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            return Ok(customer);
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _unitOfWork.Customers.DeleteByIdAsync(id);
            await _unitOfWork.SaveChangesAsync();

            return Ok("Customer has been deleted!");
        }

    }
}
