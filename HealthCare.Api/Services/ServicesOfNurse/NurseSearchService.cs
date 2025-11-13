using HealthCare.Api.DTOs.NurseSearchFilterDto;
using HealthCare.Api.DTOs.NurseServiceDTo;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Services.ServicesOfNurse;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

public class NurseSearchService : INurseSearchService
{
    private readonly IUnitOfWork _uow;

    public NurseSearchService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<NurseSearchResultDto> SearchNursesAsync(NurseSearchFilterDto filter)
    {
        var query = _uow.NurseProfiles.GetAllQueryable();

        if (filter.ServiceTypeId.HasValue)
            query = query.Where(n => n.NurseServiceTypes.Any(ns => ns.ServiceTypeId == filter.ServiceTypeId.Value));

        if (filter.RequestedDateTime.HasValue)
        {
            var date = filter.RequestedDateTime.Value;
            var day = date.DayOfWeek;
            var time = date.TimeOfDay;

            query = query.Where(n => n.Availabilities
                .Any(a => a.IsActive && !a.IsBooked &&
                          (a.SpecificDate == null || a.SpecificDate == DateOnly.FromDateTime(date)) &&
                          a.DayOfWeek == day &&
                          a.StartTime <= time && a.EndTime > time));
        }

        if (!string.IsNullOrEmpty(filter.City))
            query = query.Where(n => n.City == filter.City);

        if (filter.MinPrice.HasValue)
            query = query.Where(n => n.NurseServiceTypes.Any(ns => ns.Price >= filter.MinPrice.Value));

        if (filter.MaxPrice.HasValue)
            query = query.Where(n => n.NurseServiceTypes.Any(ns => ns.Price <= filter.MaxPrice.Value));

        if (filter.MinRating.HasValue)
            query = query.Where(n => n.AvgRating >= filter.MinRating.Value);

        var total = await query.CountAsync();

        var items = await query.Skip((filter.PageNumber - 1) * filter.PageSize)
                               .Take(filter.PageSize)
                               .Select(n => new NurseServiceInfoDto
                               {
                                   NurseProfileId = n.Id,
                                   NurseUserId = n.UserId,
                                   NurseFullName = n.FullName,
                                   ServiceTypeNames = n.NurseServiceTypes.Select(ns => ns.ServiceType.Name),
                                   AvgRating = n.AvgRating,
                                   ProfileImageUrl = n.ProfileImagePath,
                                   Price = n.NurseServiceTypes.Any()  ? n.NurseServiceTypes.First().Price :
                                   (decimal?)null

                               }).ToListAsync();

        return new NurseSearchResultDto
        {
            Items = items,
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }
}
