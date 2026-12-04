using System;
using System.Text.Json;
using MarketPlace.Domain.Products.ValueObjects;
using MarketPlace.Domain.Vendors.ValueObjects;
using System.Text.Json.Serialization;
using MarketPlace.Domain.Orders.ValueObjects;


namespace MarketPlace.Infrastructure.Persistence.Outbox.Converters;

public class OrderIdJsonConverter : System.Text.Json.Serialization.JsonConverter<OrderId>
{
     public override OrderId Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
         if (reader.TokenType == JsonTokenType.String)
        return OrderId.Create(reader.GetGuid());

    if (reader.TokenType == JsonTokenType.StartObject)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement.GetProperty("Value").GetGuid();
        return OrderId.Create(value);
    }

    throw new JsonException("Invalid OrderId format.");
    }

    public override void Write(
        Utf8JsonWriter writer,
        OrderId value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}