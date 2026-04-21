using Microsoft.EntityFrameworkCore;

namespace ProductManagementAPI.Models
{
    public class Product


    {

        public int ProductId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }


        [Precision(18, 2)]
        public decimal Price { get; set; }

        public int Stock { get; set; }




        //================//
        //  Foreign Keys  //
        //================//

        public int CategoryId { get; set; }
        public Category? Category { get; set; }


        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }





    }




}
