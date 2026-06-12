using DeviceRepair.Core.Dtos;
using DeviceRepair.Core.Dtos.Common;
using DeviceRepair.Core.Dtos.Output.RepairOrder;
using DeviceRepair.Core.Interfaces;
using DeviceRepair.Infrastructure.Utils;

namespace DeviceRepair.Infrastructure.Repositories
{
    public class OrderDapperRepository : IOrderDapperRepository
    {
        public async Task<PageResult<OrderPageOutput>> GetOrderPageListAsync(PageQuery dto)
        {
            var pageResult = new PageResult<OrderPageOutput>
            {
                PageIndex = dto.PageIndex,
                PageSize = dto.PageSize
            };

            // 1. 查询总条数
            string countSql = @"
                SELECT COUNT(1) 
                FROM RepairOrders o
                LEFT JOIN Users u ON o.UserId = u.Id
                LEFT JOIN Devices d ON o.DeviceId = d.Id
                WHERE o.IsDeleted = 0";
            pageResult.Total = await DapperHelper.ExecuteAsync(countSql);

            // 2. 分页联表查询
            int skip = (dto.PageIndex - 1) * dto.PageSize;
            string dataSql = $@"
                SELECT o.Id, u.UserName, d.DeviceName, o.ProblemDesc, o.OrderStatus, o.CreateTime
                FROM RepairOrders o
                LEFT JOIN Users u ON o.UserId = u.Id
                LEFT JOIN Devices d ON o.DeviceId = d.Id
                WHERE o.IsDeleted = 0
                ORDER BY o.CreateTime DESC
                OFFSET {skip} ROWS FETCH NEXT {dto.PageSize} ROWS ONLY";

            pageResult.Data = await DapperHelper.QueryAsync<OrderPageOutput>(dataSql);
            return pageResult;
        }
    }
}
