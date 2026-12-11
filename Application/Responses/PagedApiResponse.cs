using System.Net;

namespace Application.Responses;

public class PagedApiResponse<T> : ApiResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }

    public PagedApiResponse(HttpStatusCode code, string message, T? data, int totalRecords, int pageNumber, int pageSize)
        : base(code, message, data)
    {
        TotalRecords = totalRecords;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }
}
