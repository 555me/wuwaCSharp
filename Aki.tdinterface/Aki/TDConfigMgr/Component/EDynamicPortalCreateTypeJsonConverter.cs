using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EDynamicPortalCreateTypeJsonConverter : JsonConverter<EDynamicPortalCreateType>
{
	public override EDynamicPortalCreateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDynamicPortalCreateType.Bullet;
		}
		return EDynamicPortalCreateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDynamicPortalCreateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
