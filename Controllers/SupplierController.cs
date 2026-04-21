using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;



namespace ProductManagementAPI.Controllers


{


    [Route("api/[controller]")]
    [ApiController]


    public class SupplierController : ControllerBase


    {


        private readonly ApplicationDbContext _context;



        public SupplierController(ApplicationDbContext context)



        {


            _context = context;


        }

 
        
        [HttpGet]
        
        
        public async Task<IActionResult> Get()
        
        
        {
        
            
            return Ok(await _context.Suppliers.ToListAsync());
        
        
        }


      
        [HttpPost]
       
        
       
        public async Task<IActionResult> Post(Supplier supplier)
       
        
        {
         
            
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return Ok(supplier);



        }


        [HttpPut("{id}")]
       
        
        public async Task<IActionResult> Put(int id, Supplier supplier)
        
        
        
        {
           
            
            
            var existing = await _context.Suppliers.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = supplier.Name;

            await _context.SaveChangesAsync();
            return Ok("Updated");



        }




        [HttpDelete("{id}")]



        public async Task<IActionResult> Delete(int id)



        {
           
            
            
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound();

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            return Ok("Deleted");



        }



    }




}