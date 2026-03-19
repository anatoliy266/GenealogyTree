using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.FileSystemGlobbing;
using System.Text.Json.Serialization;

namespace GenealogyTree.DTO
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Sex
    {
        Undefined,
        Male,
        Female,
    }

    public record PersonDTO
    {
        public string? Name { get; init; }
        public int? Age { get; init; }
        public DateTimeOffset? Birthday { get; init; }
        public Sex Sex { get; set; }
        public int? Father{  get; init; }
        public int? Mother{ get; init; }
    }
}
