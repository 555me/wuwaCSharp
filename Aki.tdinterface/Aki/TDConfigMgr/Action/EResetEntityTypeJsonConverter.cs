using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EResetEntityTypeJsonConverter : JsonConverter<EResetEntityType>
{
	public override EResetEntityType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EResetEntityType.TeleControl;
		}
		return EResetEntityTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EResetEntityType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
