using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EWuWaGoGridLinkTypeJsonConverter : JsonConverter<EWuWaGoGridLinkType>
{
	public override EWuWaGoGridLinkType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWuWaGoGridLinkType.EmptyGrid;
		}
		return EWuWaGoGridLinkTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWuWaGoGridLinkType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
