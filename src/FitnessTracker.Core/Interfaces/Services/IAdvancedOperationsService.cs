using FitnessTracker.Core.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Entities.Enums;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IAdvancedOperationsService
    {
        Expression<Func<Workout, bool>>? GetFiltersExpression(FiltersDto? filters);
        Expression<Func<Workout, object>>? GetSortingExpression(SortingType? sortingType);
    }
}