using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveDanmakuClearTypeJsonConverter : JsonConverter<ELiveDanmakuClearType>
{
	public override ELiveDanmakuClearType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveDanmakuClearType.FinishCurrent;
		}
		return ELiveDanmakuClearTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveDanmakuClearType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
