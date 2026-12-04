using System;
using System.Text.Json;
using MarketPlace.Domain.Products.ValueObjects;
using MarketPlace.Domain.Vendors.ValueObjects;
using System.Text.Json.Serialization;
using MarketPlace.Domain.Payments.ValueObjects;


namespace MarketPlace.Infrastructure.Persistence.Outbox.Converters;

public class PaymentIdJsonConverter : System.Text.Json.Serialization.JsonConverter<PaymentId>
{
     public override PaymentId Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        return PaymentId.Create(reader.GetGuid());

    if (reader.TokenType == JsonTokenType.StartObject)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement.GetProperty("Value").GetGuid();
        return PaymentId.Create(value);
    }

    throw new JsonException("Invalid PaymentId format.");
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentId value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}