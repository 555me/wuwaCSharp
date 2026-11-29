using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMotorInteractConstraintTypeJsonConverter : JsonConverter<EMotorInteractConstraintType>
{
	public override EMotorInteractConstraintType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorInteractConstraintType.FaceToTarget;
		}
		return EMotorInteractConstraintTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorInteractConstraintType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
