using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveForceDanmakuStateJsonConverter : JsonConverter<ELiveForceDanmakuState>
{
	public override ELiveForceDanmakuState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveForceDanmakuState.Force;
		}
		return ELiveForceDanmakuStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveForceDanmakuState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
