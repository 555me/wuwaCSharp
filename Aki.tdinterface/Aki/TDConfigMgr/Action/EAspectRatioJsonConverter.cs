using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAspectRatioJsonConverter : JsonConverter<EAspectRatio>
{
	public override EAspectRatio Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAspectRatio.Ratio16x9;
		}
		return EAspectRatioExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAspectRatio value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
