using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveUiTypeJsonConverter : JsonConverter<ELiveUiType>
{
	public override ELiveUiType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveUiType.Start;
		}
		return ELiveUiTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveUiType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
