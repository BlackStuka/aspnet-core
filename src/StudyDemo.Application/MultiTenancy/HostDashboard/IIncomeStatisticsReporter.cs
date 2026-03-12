using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudyDemo.MultiTenancy.HostDashboard.Dto;

namespace StudyDemo.MultiTenancy.HostDashboard
{
    public interface IIncomeStatisticsService
    {
        Task<List<IncomeStastistic>> GetIncomeStatisticsData(DateTime startDate, DateTime endDate,
            ChartDateInterval dateInterval);
    }
}