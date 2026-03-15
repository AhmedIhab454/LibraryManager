using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManager.Core.Intities;

namespace LibraryManager.Core.Interfaces.Repositories
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book?> GetByISNAsync(string isbn);
        Task<List<Book>> GetAvailableBooksAsync();
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
            Task DeleteAsync(Book book);
        Task SaveChangesAsync();




    }
}
