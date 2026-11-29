using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENpcStandbyShowModeJsonConverter : JsonConverter<ENpcStandbyShowMode>
{
	public override ENpcStandbyShowMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcStandbyShowMode.Finite;
		}
		return ENpcStandbyShowModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcStandbyShowMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
