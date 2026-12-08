namespace ThabeSoft.Modbus.Primitives;


/// <summary>
/// 响应结果
/// </summary>
public readonly record struct Result
{
    /// <summary>
    /// 成功的结果
    /// </summary>
    public static Result Success => default;


    private readonly ErrorTypes _errors;
    private Result(ErrorTypes error) => _errors = error;


    /// <summary>
    /// 是否是成功的结果
    /// </summary>
    public bool IsSuccess => _errors == ErrorTypes.None;

    /// <summary>
    /// 是否包含指定的错误
    /// </summary>
    /// <param name="error">要判断包含的错误</param>
    public bool ContainsError(ErrorTypes error)
    {
        return (_errors & error) == _errors;
    }
    /// <summary>
    /// 获取所有错误
    /// </summary>
    public IEnumerable<ErrorTypes> GetErrors()
    {
        // 如果没有任何错误，直接返回空
        if (_errors == ErrorTypes.None)
            yield break;

        // 遍历所有的可能值
        var value = (int)_errors;

        while (value != 0)
        {
            // 提取最低位的 1（比如 1010 & 0010 -> 0010）
            int lowestBit = value & -value;

            // 转换为枚举返回
            yield return (ErrorTypes)lowestBit;

            // 把最低位的 1 清掉（比如 1010 ^ 0010 -> 1000）
            value ^= lowestBit;
        }
    }

    /// <summary>
    /// 根据此类型的结果返回一个新的错误结果
    /// </summary>
    /// <param name="error">要追加的错误类型</param>
    /// <returns>新的错误结果</returns>
    public Result WithError(ErrorTypes error)
    {
        return new(_errors | error);
    }


    /// <summary>
    /// 合并两个结果返回一个新的结果
    /// </summary>
    /// <param name="left">左值</param>
    /// <param name="right">右值</param>
    /// <returns>新的错误结果</returns>
    public static Result operator |(Result left, Result right) => left.WithError(right._errors);
    /// <summary>
    /// 将错误合并到一个新的结果中
    /// </summary>
    /// <param name="result">结果</param>
    /// <param name="errors">错误</param>
    /// <returns>新的错误结果</returns>
    public static Result operator |(Result result, ErrorTypes errors) => result.WithError(errors);


    /// <summary>
    /// 用错误类型创建结果
    /// </summary>
    public static implicit operator Result(ErrorTypes error) => new(error);
    /// <summary>
    /// 将结果转为错误类型
    /// </summary>
    public static implicit operator ErrorTypes(Result result) => result._errors;

    /// <summary>
    /// 转为是否有错误的布尔值
    /// </summary>
    public static implicit operator bool(Result result) => result.IsSuccess;



    public override string ToString()
    {
        var errors = GetErrors().ToArray();

        if (errors.Length == 0) return "Success";
        return $"[{string.Join(",", errors)}]";
    }
}