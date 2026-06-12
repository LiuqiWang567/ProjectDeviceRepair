using System.ComponentModel.DataAnnotations;

namespace DeviceRepair.Core.Entities
{
    public class Device
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string DeviceName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? DeviceType { get; set; }

        [MaxLength(100)]
        public string? Location { get; set; }

        public bool IsDeleted { get; set; }
    }
}
