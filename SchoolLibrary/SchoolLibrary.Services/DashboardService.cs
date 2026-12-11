using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class DashboardService(IStatsRepository repository)
{
    public const int DueSoonDays = 3;

    public DashboardStats GetStats(DateTime today) => repository.GetStats(today, DueSoonDays);
}
