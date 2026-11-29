using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESplineMoveDriveModeJsonConverter : JsonConverter<ESplineMoveDriveMode>
{
	public override ESplineMoveDriveMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESplineMoveDriveMode.InputDriven;
		}
		return ESplineMoveDriveModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESplineMoveDriveMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
