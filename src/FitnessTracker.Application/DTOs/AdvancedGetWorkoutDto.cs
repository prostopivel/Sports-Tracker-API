using FitnessTracker.Core.DTOs;
using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.Application.DTOs
{
    public record AdvancedGetWorkoutDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public SortingType? SortingType { get; set; } = Core.Entities.Enums.SortingType.None;
        public FiltersDto? Filters { get; set; }
    }
}
