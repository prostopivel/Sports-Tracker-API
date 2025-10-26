using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.Core.DTOs
{
    public record FiltersDto
    {
        public WorkoutType? WorkoutType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public TimeSpan? MinDuration { get; set; }
        public TimeSpan? MaxDuration { get; set; }
        public int? MinCalories { get; set; }
        public int? MaxCalories { get; set; }
    }
}
