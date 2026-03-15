using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManager.Core.Intities;

namespace LibraryManager.Core.Interfaces.Services
{
    public interface IBorrowRecordService
    {
        Task<List<BorrowRecord>> GetAllAsync();
        Task<BorrowRecord?> GetByIdAsync(int id);
        Task<List<BorrowRecord>> GetByMemberIdAsync(int memberId);
        Task<BorrowRecord> BorrowBookAsync(int bookId, int memberId);
        Task<BorrowRecord?> ReturnBookAsync(int borrowRecordId);
    }
}
