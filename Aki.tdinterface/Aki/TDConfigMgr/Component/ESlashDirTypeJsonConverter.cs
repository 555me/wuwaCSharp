using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESlashDirTypeJsonConverter : JsonConverter<ESlashDirType>
{
	public override ESlashDirType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESlashDirType.Horizontal;
		}
		return ESlashDirTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESlashDirType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
