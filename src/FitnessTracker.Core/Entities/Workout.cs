using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.Core.Entities
{
    public class Workout : IDocument
    {
        public string Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserId { get; set; }
        public string Title { get; set; }
        public WorkoutType Type { get; set; }
        public List<Exercise> Exercises { get; set; } = new();
        public TimeSpan Duration { get; set; }
        public int CaloriesBurned { get; set; }
        public List<string> ProgressPhotos { get; set; } = new();
        public DateTime WorkoutDate { get; set; }
    }
}
