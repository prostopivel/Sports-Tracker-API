using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace FitnessTracker.Infrastructure.Data.Converters
{
    /// <summary>
    /// A value converter that serializes and deserializes objects to and from JSON strings.
    /// Implements <see cref="ValueConverter{TModel, TProvider}"/> for storing complex types as JSON in the database.
    /// </summary>
    public class JsonValueConverter<T> : ValueConverter<T, string>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JsonValueConverter{T}"/> class.
        /// Configures the converter to use System.Text.Json for serialization and deserialization.
        /// </summary>
        public JsonValueConverter() : base(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
            v => JsonSerializer.Deserialize<T>(v, (JsonSerializerOptions)null!)
                ?? default!)
        {
        }
    }
}