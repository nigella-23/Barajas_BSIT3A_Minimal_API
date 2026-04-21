using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;



namespace ProductManagementAPI.Controllers



{
   
    
    
    [Route("api/[controller]")]


    [ApiController]


    public class CustomerController : ControllerBase


    {
      
        
        
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)



        {


            _context = context;


        }



        [HttpGet]


        public async Task<IActionResult> Get()


        {


            return Ok(await _context.Customers.ToListAsync());



        }



        [HttpPost]


        public async Task<IActionResult> Post(Customer customer)


        {


            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return Ok(customer);


        }



        [HttpPut("{id}")]


        public async Task<IActionResult> Put(int id, Customer customer)



        {


            var existing = await _context.Customers.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = customer.Name;
            existing.Email = customer.Email;

            await _context.SaveChangesAsync();
            return Ok("Updated");



        }




        [HttpDelete("{id}")]


        public async Task<IActionResult> Delete(int id)


        {


            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return Ok("Deleted");



        }


    }


}