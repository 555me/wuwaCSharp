using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECustomScreenTypeJsonConverter : JsonConverter<ECustomScreenType>
{
	public override ECustomScreenType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECustomScreenType.Spine;
		}
		return ECustomScreenTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECustomScreenType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
