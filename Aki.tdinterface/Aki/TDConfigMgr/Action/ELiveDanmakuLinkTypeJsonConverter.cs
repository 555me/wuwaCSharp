using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveDanmakuLinkTypeJsonConverter : JsonConverter<ELiveDanmakuLinkType>
{
	public override ELiveDanmakuLinkType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveDanmakuLinkType.KeepCurrent;
		}
		return ELiveDanmakuLinkTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveDanmakuLinkType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
