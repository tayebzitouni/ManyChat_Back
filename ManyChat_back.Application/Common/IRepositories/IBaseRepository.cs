using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using System.Linq.Expressions;

namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IBaseRepository<T>
        where T : class
    {
        Task<(List<T> Data, int TotalCount)> GetAllWithPaginationAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string[] includes = null,
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null
        );

        Task<T> FindById(int id);

        Task<bool> CheckExistsAsync(Expression<Func<T, bool>> expression);

        Task<StatusOperation> CreateItemAsync(T item);
        Task<StatusOperation> CreateRangeAsync(List<T> items);
        StatusOperation UpdateItem(T item);
        StatusOperation DeleteItem(T item);
        StatusOperation DeleteItems(ICollection<T> items);
        Task<IEnumerable<Post>> GetScheduledPostsAsync(DateTime now);
        Task<T> GetItemWithExs(Expression<Func<T, bool>> expression, string[] inclueds = null);
        Task<List<T>> GetItemsWithExs(
            Expression<Func<T, bool>> expression,
            string[] inclueds = null
        );

        StatusOperation UpdateItemsList(List<T> items);

        Task<ICollection<T>> Search(string query, int page, int pageSize);
    }
}
