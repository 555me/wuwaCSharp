using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EInteractIconJsonConverter : JsonConverter<EInteractIcon>
{
	public override EInteractIcon Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractIcon.Dialog;
		}
		return EInteractIconExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractIcon value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
