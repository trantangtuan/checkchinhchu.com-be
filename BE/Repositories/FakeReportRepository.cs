using BE.Data;
using BE.Models;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class FakeReportRepository : Repository<FakeReport>, IFakeReportRepository
{
    public FakeReportRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<FakeReport>> GetRecentAsync(int count = 20)
    {
        return await _dbSet
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<FakeReport>> GetApprovedRecentAsync(int count = 50)
    {
        return await _dbSet
            .Where(r => r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
}
