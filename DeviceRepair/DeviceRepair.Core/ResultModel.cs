namespace DeviceRepair.Core
{
    /// <summary>
    /// RESTful 统一接口返回格式
    /// </summary>
    public class ResultModel<T>
    {
        public int Code { get; set; }
        public string Msg { get; set; } = string.Empty;
        public T? Data { get; set; }

        /// <summary>
        /// 成功返回
        /// </summary>
        public static ResultModel<T> Success(T? data, string msg = "请求成功")
        {
            return new ResultModel<T>
            {
                Code = 200,
                Msg = msg,
                Data = data
            };
        }

        /// <summary>
        /// 失败返回
        /// </summary>
        public static ResultModel<T> Fail(string msg = "请求失败", int code = 400)
        {
            return new ResultModel<T>
            {
                Code = code,
                Msg = msg
            };
        }
    }
}
