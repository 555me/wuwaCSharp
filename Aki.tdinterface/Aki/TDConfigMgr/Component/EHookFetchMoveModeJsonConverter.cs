using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EHookFetchMoveModeJsonConverter : JsonConverter<EHookFetchMoveMode>
{
	public override EHookFetchMoveMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHookFetchMoveMode.Uniform;
		}
		return EHookFetchMoveModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHookFetchMoveMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
