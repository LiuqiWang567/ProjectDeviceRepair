using System.ComponentModel.DataAnnotations;

namespace DeviceRepair.Core.Dtos.Input.Device
{
    /// <summary>
    /// 新增/编辑设备入参
    /// </summary>
    public class DeviceInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "设备名称不能为空")]
        [MaxLength(100, ErrorMessage = "设备名称最长100字符")]
        public string DeviceName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? DeviceType { get; set; }

        [MaxLength(100)]
        public string? Location { get; set; }
    }
}
