using DeviceRepair.Core;
using DeviceRepair.Core.Dtos.Common;
using DeviceRepair.Core.Dtos.Input.Device;
using DeviceRepair.Core.Dtos.Output.Device;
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
    public class DeviceController : ControllerBase
    {
        private readonly IBaseRepository<Device> _deviceRepo;

        public DeviceController(IBaseRepository<Device> deviceRepo)
        {
            _deviceRepo = deviceRepo;
        }

        [HttpGet]
        public async Task<ActionResult<ResultModel<List<DeviceOutput>>>> GetList()
        {
            var list = await _deviceRepo.GetListAsync();
            var outputList = list.Select(x => x.ToOutput()).ToList();
            return Ok(ResultModel<List<DeviceOutput>>.Success(outputList));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultModel<DeviceOutput?>>> GetById(int id)
        {
            var entity = await _deviceRepo.GetByIdAsync(id);
            if (entity == null)
                return Ok(ResultModel<DeviceOutput?>.Fail("数据不存在"));

            return Ok(ResultModel<DeviceOutput?>.Success(entity.ToOutput()));
        }

        [HttpPost]
        [AllowRole(UserRole.Admin)]
        public async Task<ActionResult<ResultModel<bool>>> Add([FromBody] DeviceInput dto)
        {
            var entity = dto.ToEntity();
            await _deviceRepo.AddAsync(entity);
            return Ok(ResultModel<bool>.Success(true, "新增成功"));
        }

        [HttpPut]
        [AllowRole(UserRole.Admin)]
        public async Task<ActionResult<ResultModel<bool>>> Update([FromBody] DeviceInput dto)
        {
            var entity = dto.ToEntity();
            await _deviceRepo.UpdateAsync(entity);
            return Ok(ResultModel<bool>.Success(true, "修改成功"));
        }

        [HttpDelete("{id}")]
        [AllowRole(UserRole.Admin)]
        public async Task<ActionResult<ResultModel<bool>>> Delete(int id)
        {
            await _deviceRepo.DeleteAsync(id);
            return Ok(ResultModel<bool>.Success(true, "删除成功"));
        }
    }
}
