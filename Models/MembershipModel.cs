using System.ComponentModel.DataAnnotations;

namespace toka_fitness.Models
{
    public class MembershipModel
    {
        public required int Id { get; set; }
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Membership name must be between 3-30 characters")]
        public required string Name { get; set; }
        public required Decimal Price { get; set; }
        [StringLength(250, MinimumLength = 10, ErrorMessage = "Memebership description must be between 10-250 characters")]
        public required string Description { get; set; }
    }
}
