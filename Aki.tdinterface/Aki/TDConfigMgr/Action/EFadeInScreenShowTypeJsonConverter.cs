using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFadeInScreenShowTypeJsonConverter : JsonConverter<EFadeInScreenShowType>
{
	public override EFadeInScreenShowType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFadeInScreenShowType.White;
		}
		return EFadeInScreenShowTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFadeInScreenShowType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
