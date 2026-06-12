using DeviceRepair.Core;
using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DeviceRepair.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SystemMessageController : ControllerBase
    {
        private readonly IBaseRepository<SystemMessage> _msgRepo;

        public SystemMessageController(IBaseRepository<SystemMessage> msgRepo)
        {
            _msgRepo = msgRepo;
        }

        [HttpGet]
        public async Task<ActionResult<ResultModel<List<SystemMessage>>>> GetList()
        {
            var list = await _msgRepo.GetListAsync();
            return Ok(ResultModel<List<SystemMessage>>.Success(list));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultModel<SystemMessage?>>> GetById(int id)
        {
            var data = await _msgRepo.GetByIdAsync(id);
            return Ok(ResultModel<SystemMessage?>.Success(data));
        }

        [HttpPost]
        public async Task<ActionResult<ResultModel<bool>>> Add([FromBody] SystemMessage dto)
        {
            await _msgRepo.AddAsync(dto);
            return Ok(ResultModel<bool>.Success(true, "消息新增成功"));
        }

        [HttpPut]
        public async Task<ActionResult<ResultModel<bool>>> Update([FromBody] SystemMessage dto)
        {
            await _msgRepo.UpdateAsync(dto);
            return Ok(ResultModel<bool>.Success(true, "消息修改成功"));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultModel<bool>>> Delete(int id)
        {
            await _msgRepo.DeleteAsync(id);
            return Ok(ResultModel<bool>.Success(true, "消息已标记已读"));
        }
    }
}