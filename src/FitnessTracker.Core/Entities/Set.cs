using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Core.Entities
{
    [Owned]
    public class Set
    {
        public int Reps { get; set; }
        public double Weight { get; set; }
    }
}
