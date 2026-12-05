using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETextHorizontalJsonConverter : JsonConverter<ETextHorizontal>
{
	public override ETextHorizontal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETextHorizontal.Left;
		}
		return ETextHorizontalExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETextHorizontal value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
