namespace Project.Entity;
using System.ComponentModel.DataAnnotations;
public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(12)]
        public string Phone { get; set; } = "";

        public int BookId { get; set; }
        public Book? Book { get; set; }
    }




