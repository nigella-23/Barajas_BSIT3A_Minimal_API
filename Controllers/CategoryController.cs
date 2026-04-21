using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;


namespace ProductManagementAPI.Controllers
{


    [Route("api/[controller]")]
    [ApiController]



    public class CategoryController : ControllerBase

    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)



        {

            _context = context;

        }



        [HttpGet]
        
        public async Task<IActionResult> Get()
        
        
        {
        
            return Ok(await _context.Categories.ToListAsync());
        
        }



        [HttpPost]
       
        public async Task<IActionResult> Post(Category category)
        
        
        {
        
            
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);



        }

        
        
        [HttpPut("{id}")]
        
        
        public async Task<IActionResult> Put(int id, Category category)
        
        
        {
        
            
            var existing = await _context.Categories.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = category.Name;

            await _context.SaveChangesAsync();
            return Ok("Updated");



        }

       
        
        [HttpDelete("{id}")]
        
        
        public async Task<IActionResult> Delete(int id)
        
        
        {
           
            
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok("Deleted");




        }


    }



}