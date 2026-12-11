using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public interface IStatsRepository
{
    DashboardStats GetStats(DateTime today, int dueSoonDays);
}
