using System;
using System.Text.Json;
using MarketPlace.Domain.Products.ValueObjects;
using MarketPlace.Domain.Vendors.ValueObjects;
using System.Text.Json.Serialization;


namespace MarketPlace.Infrastructure.Persistence.Outbox.Converters;

public class ProductIdJsonConverter : System.Text.Json.Serialization.JsonConverter<ProductId>
{
     public override ProductId Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
          if (reader.TokenType == JsonTokenType.String)
        return ProductId.Create(reader.GetGuid());

    if (reader.TokenType == JsonTokenType.StartObject)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement.GetProperty("Value").GetGuid();
        return ProductId.Create(value);
    }


    throw new JsonException("Invalid ProductId format.");
    }

    public override void Write(
        Utf8JsonWriter writer,
        ProductId value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}