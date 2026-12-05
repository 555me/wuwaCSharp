using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECountDownUiStyleJsonConverter : JsonConverter<ECountDownUiStyle>
{
	public override ECountDownUiStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECountDownUiStyle.Common;
		}
		return ECountDownUiStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECountDownUiStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
