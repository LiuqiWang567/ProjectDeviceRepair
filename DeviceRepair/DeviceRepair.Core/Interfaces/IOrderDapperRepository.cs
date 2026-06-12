using DeviceRepair.Core.Dtos;
using DeviceRepair.Core.Dtos.Common;
using DeviceRepair.Core.Dtos.Output.RepairOrder;

namespace DeviceRepair.Core.Interfaces
{
    public interface IOrderDapperRepository
    {
        /// <summary>
        /// 工单联表分页查询
        /// </summary>
        Task<PageResult<OrderPageOutput>> GetOrderPageListAsync(PageQuery dto);
    }
}
