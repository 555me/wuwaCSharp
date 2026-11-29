using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENpcModelTypeJsonConverter : JsonConverter<ENpcModelType>
{
	public override ENpcModelType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcModelType.Mesh;
		}
		return ENpcModelTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcModelType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
