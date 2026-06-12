using DeviceRepair.Core;
using DeviceRepair.Core.Dtos.Common;
using DeviceRepair.Core.Dtos.Input.RepairOrder;
using DeviceRepair.Core.Dtos.Output.RepairOrder;
using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Enums;
using DeviceRepair.Core.Interfaces;
using DeviceRepair.Core.Utils;
using DeviceRepair.Api.Filters;
using Microsoft.AspNetCore.Mvc;

namespace DeviceRepair.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RepairOrderController : ControllerBase
    {
        private readonly IBaseRepository<RepairOrder> _orderRepo;
        private readonly IOrderDapperRepository _orderDapperRepo;

        public RepairOrderController(IBaseRepository<RepairOrder> orderRepo, IOrderDapperRepository orderDapperRepo)
        {
            _orderRepo = orderRepo;
            _orderDapperRepo = orderDapperRepo;
        }

        [HttpGet]
        public async Task<ActionResult<ResultModel<List<OrderOutput>>>> GetList()
        {
            var list = await _orderRepo.GetListAsync();
            var output = list.Select(x => x.ToOutput()).ToList();
            return Ok(ResultModel<List<OrderOutput>>.Success(output));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultModel<OrderOutput?>>> GetById(int id)
        {
            var entity = await _orderRepo.GetByIdAsync(id);
            if (entity == null)
                return Ok(ResultModel<OrderOutput?>.Fail("工单不存在"));

            return Ok(ResultModel<OrderOutput?>.Success(entity.ToOutput()));
        }

        [HttpPost]
        [AllowRole(UserRole.Staff, UserRole.RepairMan)]
        public async Task<ActionResult<ResultModel<bool>>> Add([FromBody] OrderInput dto)
        {
            var entity = dto.ToEntity();
            entity.CreateTime = DateTime.Now;
            entity.OrderStatus = OrderStatus.WaitAccept;
            await _orderRepo.AddAsync(entity);
            return Ok(ResultModel<bool>.Success(true, "工单提交成功"));
        }

        [HttpPut]
        [AllowRole(UserRole.Admin)]
        public async Task<ActionResult<ResultModel<bool>>> Update([FromBody] OrderInput dto)
        {
            var entity = dto.ToEntity();
            await _orderRepo.UpdateAsync(entity);
            return Ok(ResultModel<bool>.Success(true, "工单修改成功"));
        }

        [HttpDelete("{id}")]
        [AllowRole(UserRole.Admin)]
        public async Task<ActionResult<ResultModel<bool>>> Delete(int id)
        {
            await _orderRepo.DeleteAsync(id);
            return Ok(ResultModel<bool>.Success(true, "工单删除成功"));
        }

        /// <summary>
        /// Dapper 联表分页查询
        /// </summary>
        [HttpGet("page")]
        public async Task<ActionResult<ResultModel<PageResult<OrderPageOutput>>>> GetPageList([FromQuery] PageQuery dto)
        {
            var pageData = await _orderDapperRepo.GetOrderPageListAsync(dto);
            return Ok(ResultModel<PageResult<OrderPageOutput>>.Success(pageData));
        }
    }
}
