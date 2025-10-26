using FitnessTracker.Core.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Entities.Enums;
using FitnessTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Services
{
    /// <summary>
    /// Service for building advanced query expressions for workout filtering and sorting.
    /// Implements <see cref="IAdvancedOperationsService"/> to provide dynamic query construction.
    /// </summary>
    public class AdvancedOperationsService : IAdvancedOperationsService
    {
        /// <summary>
        /// Builds a combined filter expression from the provided filter criteria.
        /// Combines multiple filter conditions using logical AND operations.
        /// </summary>
        /// <returns>
        /// A combined filter expression for workout queries, or null if no filters are provided.
        /// Returns null if filters parameter is null.
        /// </returns>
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

        /// <summary>
        /// Gets the sorting expression based on the specified sorting type.
        /// Maps <see cref="SortingType"/> enum values to corresponding workout property expressions.
        /// </summary>
        /// <returns>
        /// A sorting expression for the specified sorting type.
        /// Defaults to <see cref="Workout.CreatedAt"/> if no sorting type is specified or for <see cref="SortingType.None"/>.
        /// </returns>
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