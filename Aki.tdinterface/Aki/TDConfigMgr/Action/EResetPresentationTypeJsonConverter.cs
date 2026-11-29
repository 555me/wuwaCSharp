using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EResetPresentationTypeJsonConverter : JsonConverter<EResetPresentationType>
{
	public override EResetPresentationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EResetPresentationType.Failure;
		}
		return EResetPresentationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EResetPresentationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
