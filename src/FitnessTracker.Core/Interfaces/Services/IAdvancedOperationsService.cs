using FitnessTracker.Core.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Entities.Enums;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for building advanced query expressions for workout data.
    /// Implementations of this interface create dynamic LINQ expressions for filtering and sorting operations.
    /// </summary>
    public interface IAdvancedOperationsService
    {
        /// <summary>
        /// Builds a combined filter expression from the provided filter criteria.
        /// Creates a LINQ expression that can be used to filter workout collections based on multiple criteria.
        /// </summary>
        /// <returns>
        /// A combined filter expression for workout queries, or null if no filters are provided.
        /// </returns>
        Expression<Func<Workout, bool>>? GetFiltersExpression(FiltersDto? filters);

        /// <summary>
        /// Gets the sorting expression based on the specified sorting type.
        /// Maps sorting enum values to corresponding workout property expressions for ordered data retrieval.
        /// </summary>
        /// <returns>
        /// A sorting expression for the specified sorting type.
        /// </returns>
        Expression<Func<Workout, object>>? GetSortingExpression(SortingType? sortingType);
    }
}