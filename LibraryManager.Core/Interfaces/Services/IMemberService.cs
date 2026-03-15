using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManager.Core.Intities;

namespace LibraryManager.Core.Interfaces.Services
{
    public interface IMemberService
    {
        Task<List<Member>> GetAllAsync();
        Task<Member?> GetByIdAsync(int id);
        Task<Member> CreateAsync(Member member);
        Task<Member?> UpdateAsync(int id, Member member);
        Task<bool> DeleteAsync(int id);
    }
}
