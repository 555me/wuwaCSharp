using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPhantomExhibitSizeTypeJsonConverter : JsonConverter<EPhantomExhibitSizeType>
{
	public override EPhantomExhibitSizeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhantomExhibitSizeType.Small;
		}
		return EPhantomExhibitSizeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhantomExhibitSizeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
