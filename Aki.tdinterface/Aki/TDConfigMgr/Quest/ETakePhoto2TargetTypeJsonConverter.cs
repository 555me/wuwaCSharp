using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETakePhoto2TargetTypeJsonConverter : JsonConverter<ETakePhoto2TargetType>
{
	public override ETakePhoto2TargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETakePhoto2TargetType.Entity;
		}
		return ETakePhoto2TargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETakePhoto2TargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
