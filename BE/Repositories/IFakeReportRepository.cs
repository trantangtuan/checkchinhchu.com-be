using BE.Models;

namespace BE.Repositories;

public interface IFakeReportRepository : IRepository<FakeReport>
{
    Task<IEnumerable<FakeReport>> GetRecentAsync(int count = 20);
    Task<IEnumerable<FakeReport>> GetApprovedRecentAsync(int count = 50);
}
