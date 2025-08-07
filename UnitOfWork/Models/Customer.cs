using System.ComponentModel.DataAnnotations;

namespace UnitOfWork.Models
{
    public class Customer
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Address { get; set; }
    }
}
