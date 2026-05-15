using Dapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using ManyChat_back.InfraStructre.Data.Contexts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace ManyChat_back.InfraStructre.Data.Repositories
{
    public class BaseRepository<T>(ApplicationDbContext context, IConfiguration configuration)
        : IBaseRepository<T>
        where T : class
    {
        private ApplicationDbContext _context { get; set; } = context;

        private IConfiguration _configuration = configuration;

        public async Task<bool> CheckExistsAsync(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().AnyAsync(expression);
        }

        public async Task<StatusOperation> CreateItemAsync(T item)
        {
            var result = new StatusOperation();

            var Resultcreating = await _context.Set<T>().AddAsync(item);

            if (Resultcreating != null)
            {
                result.IsSuccess = true;
                result.Message = "Created Successfully";
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "Created Failed";
            }

            return result;
        }

        public StatusOperation DeleteItem(T item)
        {
            var result = new StatusOperation();

            try
            {
                _context.Set<T>().Remove(item);
                result.IsSuccess = true;
                result.Message = "Deleted Successfully";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                result.IsSuccess = false;
                result.Message = "Deleted Failed";
            }

            return result;
        }

        public async Task<T> FindById(int id)
        {
            var result = await _context.Set<T>().FindAsync(id);

            return result;
        }

        public async Task<(List<T> Data, int TotalCount)> GetAllWithPaginationAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string[] includes = null,
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null
        )
        {
            IQueryable<T> query = _context.Set<T>().AsQueryable();

            // Includes
            if (includes != null)
            {
                foreach (var include in includes.Where(i => !string.IsNullOrWhiteSpace(i)))
                {
                    query = query.Include(include);
                }
            }

            // Filter
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // Distinct على مستوى SQL
            query = query.Distinct();

            // Total count بعد الـ Distinct
            var totalCount = await query.CountAsync();

            // Order
            query =
                orderBy != null ? orderBy(query) : query.OrderBy(x => EF.Property<object>(x, "Id"));

            // Pagination
            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<List<T>> GetItemsWithExs(
            Expression<Func<T, bool>> expression,
            string[] Includes = null
        )
        {
            IQueryable<T> data = _context.Set<T>().Where(expression);

            if (Includes != null)
                foreach (var include in Includes)
                    data = data.Include(include).AsSplitQuery();

            return await data.ToListAsync();
        }

        public async Task<T> GetItemWithExs(
            Expression<Func<T, bool>> expression,
            string[] inclueds = null
        )
        {
            IQueryable<T> items = _context.Set<T>().Where(expression);

            if (inclueds != null)
                foreach (var include in inclueds)
                    items = items.Include(include);

            return await items.FirstOrDefaultAsync();
        }

        public StatusOperation UpdateItem(T item)
        {
            var result = new StatusOperation();

            var resultUpdating = _context.Set<T>().Update(item);

            if (resultUpdating != null)
            {
                result.IsSuccess = true;
                result.Message = "Updated Successfully";
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "Updated Failed";
            }
            return result;
        }

        public StatusOperation UpdateItemsList(List<T> items)
        {
            var result = new StatusOperation();

            try
            {
                _context.Set<T>().UpdateRange(items);
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                result.IsSuccess = false;
                result.Message = "Updated Failed";
            }

            return result;
        }

        public List<T> GetAllBlazingFast()
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DevlopmentConnection")
            );
            return connection.Query<T>("SELECT * FROM categories").ToList();
        }

        public async Task<StatusOperation> CreateRangeAsync(List<T> items)
        {
            var result = new StatusOperation();
            try
            {
                await _context.Set<T>().AddRangeAsync(items);
                result.IsSuccess = true;
                result.Message = "Created Successfully";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                result.IsSuccess = false;
                result.Message = "Created Failed";
            }
            return result;
        }

        public List<T> GetAll(
            string[] includes = null,
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null
        )
        {
            IQueryable<T> query = _context.Set<T>().AsQueryable();

            if (includes != null)
            {
                foreach (var include in includes.Where(i => !string.IsNullOrWhiteSpace(i)))
                {
                    query = query.Include(include);
                }
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }
            return query.ToList();
        }

        public async Task<int> GetCountAsync(Expression<Func<T, bool>> expression = null)
        {
            var query = _context.Set<T>().AsNoTracking();

            return expression == null
                ? await query.CountAsync()
                : await query.CountAsync(expression);
        }

        public StatusOperation DeleteItems(ICollection<T> items)
        {
            var result = new StatusOperation();
            try
            {
                _context.Set<T>().RemoveRange(items);
                result.IsSuccess = true;
                result.Message = "Deleted Successfully";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                result.IsSuccess = false;
                result.Message = "Deleted Failed";
            }
            return result;
        }

        public async Task<ICollection<T>> Search(string query, int page = 1, int pageSize = 5)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DevlopmentConnection")
            );

            var sql =
                @"
                        SELECT * 
                        FROM Categories 
                        WHERE NameEn LIKE @Query OR NameAr LIKE @Query
                        ORDER BY Id
                        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                    ";

            var result = await connection.QueryAsync<T>(
                sql,
                new
                {
                    Query = $"%{query}%",
                    Offset = (page - 1) * pageSize,
                    PageSize = pageSize,
                }
            );

            return result.ToList();
        }

        public async Task<IEnumerable<Post>> GetScheduledPostsAsync(DateTime now)
        {
             now = DateTime.Now; // instead of DateTime.UtcNow
            return await _context.Posts
                .Include(p => p.facebookPage)
                .Where(p => p.Status == "scheduled" && p.PublishAt <= now)
                .ToListAsync();
        }
    }
}
