using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EFastReturnPosTypeJsonConverter : JsonConverter<EFastReturnPosType>
{
	public override EFastReturnPosType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFastReturnPosType.EntityPos;
		}
		return EFastReturnPosTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFastReturnPosType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
