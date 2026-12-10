using System.ComponentModel.DataAnnotations;

namespace toka_fitness.Models
{
    public class MembershipModel
    {
        public required int Id { get; set; }
        [Required(ErrorMessage = "Please enter a membership name"), StringLength(30, MinimumLength = 3, ErrorMessage = "Membership name must be between 3-30 characters")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Please enter a membership price"), Range(0, 999.99, ErrorMessage = "Price must be between 0-999.99")]
        public Decimal? Price { get; set; }
        [Required(ErrorMessage = "Please enter a membership description"), StringLength(250, MinimumLength = 10, ErrorMessage = "Memebership description must be between 10-250 characters")]
        public string? Description { get; set; }
    }
}