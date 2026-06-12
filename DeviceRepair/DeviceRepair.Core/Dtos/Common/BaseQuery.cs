namespace DeviceRepair.Core.Dtos.Common
{
    /// <summary>
    /// 通用查询基类（可扩展关键字搜索、时间范围等）
    /// </summary>
    public class BaseQuery : PageQuery
    {
        /// <summary>
        /// 关键字模糊查询
        /// </summary>
        public string? Keyword { get; set; }
    }
}
