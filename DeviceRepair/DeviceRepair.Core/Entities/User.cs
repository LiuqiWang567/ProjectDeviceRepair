using DeviceRepair.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace DeviceRepair.Core.Entities
{
    public class User
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? RealName { get; set; }

        public UserRole Role { get; set; }

        public DateTime CreateTime { get; set; }

        public bool IsDeleted { get; set; }
    }
}
