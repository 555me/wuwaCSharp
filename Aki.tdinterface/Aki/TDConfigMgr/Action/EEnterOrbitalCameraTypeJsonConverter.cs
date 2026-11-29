using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEnterOrbitalCameraTypeJsonConverter : JsonConverter<EEnterOrbitalCameraType>
{
	public override EEnterOrbitalCameraType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEnterOrbitalCameraType.ControlByMove;
		}
		return EEnterOrbitalCameraTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEnterOrbitalCameraType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
