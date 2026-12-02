using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public sealed class DateTimeUtcConverter()
    : ValueConverter<DateTime, DateTime>(
        value => new DateTime(value.Ticks, DateTimeKind.Utc),
        value => new DateTime(value.Ticks, DateTimeKind.Utc));
