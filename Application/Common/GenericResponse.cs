namespace Application.Common;

public class GenericResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();

    public int Code { get; set; }

    public static GenericResponse<T> Ok(T data, string message = "", int code = 200) =>
        new() { Success = true, Data = data, Message = message, Code = code };

    public static GenericResponse<T> Fail(string message, int code = 400, List<string>? errors = null) =>
        new() { Success = false, Message = message, Code = code, Errors = errors ?? new List<string>() };
}
