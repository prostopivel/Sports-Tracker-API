using FitnessTracker.Core.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Entities.Enums;
using FitnessTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Services
{
    public class AdvancedOperationsService : IAdvancedOperationsService
    {
        public Expression<Func<Workout, bool>>? GetFiltersExpression(FiltersDto? filters)
        {
            if (filters == null)
            {
                return null;
            }

            Expression<Func<Workout, bool>>? filtration = null;

            if (filters.WorkoutType != null)
            {
                filtration = CombineWithAnd(filtration, w => w.Type == filters.WorkoutType);
            }
            if (filters.FromDate != null)
            {
                filtration = CombineWithAnd(filtration, w => w.WorkoutDate >= filters.FromDate);
            }
            if (filters.ToDate != null)
            {
                filtration = CombineWithAnd(filtration, w => w.WorkoutDate <= filters.ToDate);
            }
            if (filters.MinDuration != null)
            {
                filtration = CombineWithAnd(filtration, w => w.Duration >= filters.MinDuration);
            }
            if (filters.MaxDuration != null)
            {
                filtration = CombineWithAnd(filtration, w => w.Duration <= filters.MaxDuration);
            }
            return filtration;
        }

        public Expression<Func<Workout, object>>? GetSortingExpression(SortingType? sortingType)
        {
            return (sortingType ?? SortingType.None) switch
            {
                SortingType.WorkoutDate => w => w.WorkoutDate,
                SortingType.CaloriesBurned => w => w.CaloriesBurned,
                _ => w => w.CreatedAt,
            };
        }

        private static Expression<Func<T, K>>? CombineWithAnd<T, K>(
            Expression<Func<T, K>>? first,
            Expression<Func<T, K>> second)
        {
            if (first == null)
            {
                return second;
            }

            var parameter = Expression.Parameter(typeof(T));

            var combinedBody = Expression.AndAlso(
                Expression.Invoke(first, parameter),
                Expression.Invoke(second, parameter));

            return Expression.Lambda<Func<T, K>>(combinedBody, parameter);
        }
    }
}
