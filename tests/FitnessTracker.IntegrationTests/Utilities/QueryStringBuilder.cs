using System.Text;

namespace FitnessTracker.IntegrationTests.Utilities
{
    internal static class QueryStringBuilder
    {
        public static string ToQueryString(object obj)
        {
            var sb = new StringBuilder();
            BuildQueryString(obj, "", sb);
            return sb.ToString();
        }

        private static void BuildQueryString(object obj, string prefix, StringBuilder sb)
        {
            var firstProperty = prefix == string.Empty;

            foreach (var prop in obj.GetType().GetProperties())
            {
                var value = prop.GetValue(obj);
                if (value == null)
                {
                    continue;
                }

                var currentKey = string.IsNullOrEmpty(prefix)
                    ? prop.Name
                    : $"{prefix}.{prop.Name}";

                if (IsSimpleType(prop.PropertyType))
                {
                    if (!firstProperty)
                    {
                        sb.Append('&');
                    }
                    sb.Append($"{currentKey}={Uri.EscapeDataString(FormatValue(value))}");
                    firstProperty = false;
                }
                else if (prop.PropertyType.IsClass)
                {
                    BuildQueryString(value, currentKey, sb);
                }
            }
        }

        private static bool IsSimpleType(Type type)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                type = type.GetGenericArguments()[0];
            }

            return type.IsPrimitive
                || type.IsEnum 
                || type == typeof(string)
                || type == typeof(DateTime)
                || type == typeof(TimeSpan)
                || type == typeof(decimal)
                || type == typeof(Guid);
        }

        private static string FormatValue(object value)
        {
            return value is DateTime dateTime
                ? dateTime.ToString("O")
                : value.ToString() ?? string.Empty;
        }
    }
}
