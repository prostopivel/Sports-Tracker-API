using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Core.Entities
{
    [Owned]
    public class Exercise
    {
        public string Name { get; set; }
        public List<Set> Sets { get; set; } = new();
    }
}
