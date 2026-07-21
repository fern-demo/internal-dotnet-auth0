using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(BadRequestErrorBodyError.BadRequestErrorBodyErrorSerializer))]
[Serializable]
public readonly record struct BadRequestErrorBodyError : IStringEnum
{
    public static readonly BadRequestErrorBodyError BadRequest = new(Values.BadRequest);

    public BadRequestErrorBodyError(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static BadRequestErrorBodyError FromCustom(string value)
    {
        return new BadRequestErrorBodyError(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(BadRequestErrorBodyError value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BadRequestErrorBodyError value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BadRequestErrorBodyError value) => value.Value;

    public static explicit operator BadRequestErrorBodyError(string value) => new(value);

    internal class BadRequestErrorBodyErrorSerializer : JsonConverter<BadRequestErrorBodyError>
    {
        public override BadRequestErrorBodyError Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new BadRequestErrorBodyError(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BadRequestErrorBodyError value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BadRequestErrorBodyError ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new BadRequestErrorBodyError(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BadRequestErrorBodyError value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string BadRequest = "Bad Request";
    }
}
