using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace KanbanBoard.Infrastructure.Data.Converters;

internal class UlidToStringConverter : ValueConverter<Ulid, string>
{
    public UlidToStringConverter() : base(
        ulid => ulid.ToString(),
        str => Ulid.Parse(str))
    {
    }
}
