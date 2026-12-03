using System;
using System.Text.Json;
using MarketPlace.Domain.Vendors.ValueObjects;
using Newtonsoft.Json;

using System.Text.Json.Serialization;

namespace MarketPlace.Infrastructure.Persistence.Outbox.Converters;

public class VendorIdJsonConverter : System.Text.Json.Serialization.JsonConverter<VendorId>
{
     public override VendorId Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var value = reader.GetGuid();
        return VendorId.Create(value);
    }

    public override void Write(
        Utf8JsonWriter writer,
        VendorId value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}

