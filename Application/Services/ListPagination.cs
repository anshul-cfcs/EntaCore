using Domain.Exceptions;

namespace Application.Services
{
    internal static class ListPagination
    {
        internal const int DefaultPageSize = 10;
        private const int MaxPageSize = 100;

        internal static (int PageNo, int PageSize) Normalize(int pageNo, int pageSize)
        {
            pageNo = Math.Max(pageNo, 1);
            pageSize = pageSize > 0 ? Math.Min(pageSize, MaxPageSize) : DefaultPageSize;

            if ((long)(pageNo - 1) * pageSize > int.MaxValue)
                throw new AppException("The requested page exceeds the supported offset.");

            return (pageNo, pageSize);
        }
    }
}
