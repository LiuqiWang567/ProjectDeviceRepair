using DeviceRepair.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DeviceRepair.Api.Filters
{
    /// <summary>
    /// 允许访问的角色标记
    /// </summary>
    /// 
//    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
//限制这个标签能用在什么地方：
//Class：可以标记在整个控制器上（该控制器所有接口都生效）
//Method：可以标记在单个接口方法上
//不能用在属性、字段等其他位置。
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class AllowRoleAttribute : Attribute
    {
        public UserRole[] AllowRoles { get; }

        public AllowRoleAttribute(params UserRole[] roles)
        {
            AllowRoles = roles;
        }
    }
}
