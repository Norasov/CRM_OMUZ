namespace Application.Common;

public class PagedResponse<T> : GenericResponse<List<T>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }

    public static PagedResponse<T> Create(List<T> data, int pageNumber, int pageSize, int totalRecords, string message = "") =>
        new()
        {
            Success = true,
            Code = 200,
            Message = message,
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
        };
}
