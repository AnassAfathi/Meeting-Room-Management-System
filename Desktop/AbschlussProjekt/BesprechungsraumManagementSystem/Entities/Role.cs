using System.ComponentModel.DataAnnotations;

namespace BesprechungsraumManagementSystem.Entities
{
    public class Role
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    }
}
