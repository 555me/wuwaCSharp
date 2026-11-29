using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENoRenderPortalTypeJsonConverter : JsonConverter<ENoRenderPortalType>
{
	public override ENoRenderPortalType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENoRenderPortalType.Static;
		}
		return ENoRenderPortalTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENoRenderPortalType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
