using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActionMontageTypeJsonConverter : JsonConverter<EActionMontageType>
{
	public override EActionMontageType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EActionMontageType.Normal;
		}
		return EActionMontageTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EActionMontageType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
