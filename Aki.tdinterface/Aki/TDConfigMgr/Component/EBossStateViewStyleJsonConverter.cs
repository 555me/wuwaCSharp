using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EBossStateViewStyleJsonConverter : JsonConverter<EBossStateViewStyle>
{
	public override EBossStateViewStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBossStateViewStyle.DoubleView;
		}
		return EBossStateViewStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBossStateViewStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
