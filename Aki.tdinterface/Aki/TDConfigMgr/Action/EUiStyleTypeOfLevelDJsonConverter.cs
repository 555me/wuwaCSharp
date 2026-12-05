using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EUiStyleTypeOfLevelDJsonConverter : JsonConverter<EUiStyleTypeOfLevelD>
{
	public override EUiStyleTypeOfLevelD Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EUiStyleTypeOfLevelD.GiantSubtitle;
		}
		return EUiStyleTypeOfLevelDExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EUiStyleTypeOfLevelD value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
