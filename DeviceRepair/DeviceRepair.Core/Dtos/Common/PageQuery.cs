namespace DeviceRepair.Core.Dtos.Common
{
    /// <summary>
    /// 分页查询入参（所有分页接口统一使用）
    /// </summary>
    public class PageQuery
    {
        /// <summary>
        /// 页码，默认第1页
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 页大小，默认10条
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// 分页结果出参（所有分页接口统一返回）
    /// </summary>
    /// <typeparam name="T">列表项实体/DTO</typeparam>
    public class PageResult<T>
    {
        /// <summary>
        /// 总数据条数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 数据列表
        /// </summary>
        public List<T> Data { get; set; } = new List<T>();
    }
}
