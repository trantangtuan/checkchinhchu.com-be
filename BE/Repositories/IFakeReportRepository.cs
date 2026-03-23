using BE.Models;

namespace BE.Repositories;

public interface IFakeReportRepository : IRepository<FakeReport>
{
    Task<IEnumerable<FakeReport>> GetRecentAsync(int count = 20);
}
