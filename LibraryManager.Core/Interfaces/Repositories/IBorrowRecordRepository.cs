using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManager.Core.Intities;

namespace LibraryManager.Core.Interfaces.Repositories
{
    public interface IBorrowRecordRepository
    {
        Task<List<BorrowRecord>> GetAllAsync();
        Task<BorrowRecord?> GetByIdAsync(int id);
        Task<List<BorrowRecord>> GetByMemberIdAsync(int memberId);
        Task<List<BorrowRecord>> GetByBookIdAsync(int bookId);
        Task<BorrowRecord?> GetActiveByBookIdAsync(int bookId);


        Task AddAsync(BorrowRecord borrowRecord);
        //Task UpdateAsync(BorrowRecord borrowRecord);
        //Task DeleteAsync(BorrowRecord borrowRecord);
        Task SaveChangesAsync();
    }
}
