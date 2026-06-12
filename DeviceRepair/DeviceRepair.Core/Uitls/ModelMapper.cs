using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Dtos.Input.Device;
using DeviceRepair.Core.Dtos.Input.RepairOrder;
using DeviceRepair.Core.Dtos.Input.Message;
using DeviceRepair.Core.Dtos.Output.Account;
using DeviceRepair.Core.Dtos.Output.Device;
using DeviceRepair.Core.Dtos.Output.RepairOrder;
using DeviceRepair.Core.Dtos.Output.Message;

namespace DeviceRepair.Core.Utils
{
    /// <summary>
    /// 实体与DTO手动映射工具
    /// </summary>
    public static class ModelMapper
    {
        #region 用户映射
        public static UserOutput ToOutput(this User entity)
        {
            return new UserOutput
            {
                Id = entity.Id,
                UserName = entity.UserName,
                RealName = entity.RealName,
                Role = entity.Role,
                CreateTime = entity.CreateTime
            };
        }
        #endregion

        #region 设备映射 包含双向转换
        public static Device ToEntity(this DeviceInput dto)
        {
            return new Device
            {
                Id = dto.Id,
                DeviceName = dto.DeviceName,
                DeviceType = dto.DeviceType,
                Location = dto.Location
            };
        }

        public static DeviceOutput ToOutput(this Device entity)
        {
            return new DeviceOutput
            {
                Id = entity.Id,
                DeviceName = entity.DeviceName,
                DeviceType = entity.DeviceType,
                Location = entity.Location
            };
        }
        #endregion

        #region 工单映射
        public static RepairOrder ToEntity(this OrderInput dto)
        {
            return new RepairOrder
            {
                Id = dto.Id,
                UserId = dto.UserId,
                DeviceId = dto.DeviceId,
                ProblemDesc = dto.ProblemDesc,
                RepairUserId = dto.RepairUserId,
                RepairRemark = dto.RepairRemark
            };
        }

        public static OrderOutput ToOutput(this RepairOrder entity)
        {
            return new OrderOutput
            {
                Id = entity.Id,
                UserId = entity.UserId,
                DeviceId = entity.DeviceId,
                ProblemDesc = entity.ProblemDesc,
                OrderStatus = entity.OrderStatus,
                RepairUserId = entity.RepairUserId,
                RepairRemark = entity.RepairRemark,
                CreateTime = entity.CreateTime,
                FinishTime = entity.FinishTime
            };
        }
        #endregion

        #region 消息映射
        public static SystemMessage ToEntity(this MessageInput dto)
        {
            return new SystemMessage
            {
                Id = dto.Id,
                ReceiveUserId = dto.ReceiveUserId,
                Content = dto.Content
            };
        }

        public static MessageOutput ToOutput(this SystemMessage entity)
        {
            return new MessageOutput
            {
                Id = entity.Id,
                ReceiveUserId = entity.ReceiveUserId,
                Content = entity.Content,
                IsRead = entity.IsRead,
                CreateTime = entity.CreateTime
            };
        }
        #endregion
    }
}
