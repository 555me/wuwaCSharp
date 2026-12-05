using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENpcStandbyShowFinitelyPlayModeJsonConverter : JsonConverter<ENpcStandbyShowFinitelyPlayMode>
{
	public override ENpcStandbyShowFinitelyPlayMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcStandbyShowFinitelyPlayMode.Randomly;
		}
		return ENpcStandbyShowFinitelyPlayModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcStandbyShowFinitelyPlayMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
