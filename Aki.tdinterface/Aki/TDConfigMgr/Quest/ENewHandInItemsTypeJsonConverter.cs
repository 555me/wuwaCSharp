using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ENewHandInItemsTypeJsonConverter : JsonConverter<ENewHandInItemsType>
{
	public override ENewHandInItemsType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENewHandInItemsType.ProjectionMachine;
		}
		return ENewHandInItemsTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENewHandInItemsType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
