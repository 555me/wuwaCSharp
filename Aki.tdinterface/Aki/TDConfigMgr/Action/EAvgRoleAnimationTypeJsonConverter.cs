using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAvgRoleAnimationTypeJsonConverter : JsonConverter<EAvgRoleAnimationType>
{
	public override EAvgRoleAnimationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAvgRoleAnimationType.Idle;
		}
		return EAvgRoleAnimationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAvgRoleAnimationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
