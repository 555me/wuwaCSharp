using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAoiNotifyStateJsonConverter : JsonConverter<EAoiNotifyState>
{
	public override EAoiNotifyState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAoiNotifyState.Open;
		}
		return EAoiNotifyStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAoiNotifyState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
