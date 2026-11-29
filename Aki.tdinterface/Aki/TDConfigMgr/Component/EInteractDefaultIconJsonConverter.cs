using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInteractDefaultIconJsonConverter : JsonConverter<EInteractDefaultIcon>
{
	public override EInteractDefaultIcon Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractDefaultIcon.Collect;
		}
		return EInteractDefaultIconExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractDefaultIcon value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
