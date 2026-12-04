using Evently.Modules.Attendance.Application.EventStatistics.ViewModels;
using Riok.Mapperly.Abstractions;
using EventStatisticsEntity = Evently.Modules.Attendance.Application.EventStatistics.EventStatistics;

namespace Evently.Modules.Attendance.Application.EventStatistics.Mappers;

[Mapper]
public static partial class EventStatisticsMapper
{
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public static partial GetEventStatisticsViewModel ToViewModel(this EventStatisticsEntity eventStatistics);
}
