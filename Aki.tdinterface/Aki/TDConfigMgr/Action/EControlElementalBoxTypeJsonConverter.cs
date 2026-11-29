using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EControlElementalBoxTypeJsonConverter : JsonConverter<EControlElementalBoxType>
{
	public override EControlElementalBoxType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EControlElementalBoxType.Capture;
		}
		return EControlElementalBoxTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EControlElementalBoxType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
