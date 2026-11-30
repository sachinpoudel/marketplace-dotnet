using MarketPlace.Application.Features.Admin.Users.Dto;

namespace MarketPlace.Application.Common.Models;

public sealed class PaginatedList<T>
{
    private List<UserDto> users;
    private int pageSize;

    public List<T> Items { get; }
    public int PageNumber { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public PaginatedList(List<T> items, int count, int pageNumber, int pageSize)
    {
        PageNumber = pageNumber;
        TotalCount = count;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        Items = items;
    }

    public PaginatedList(List<UserDto> users, int pageNumber, int pageSize)
    {
        this.users = users;
        PageNumber = pageNumber;
        this.pageSize = pageSize;
    }
}