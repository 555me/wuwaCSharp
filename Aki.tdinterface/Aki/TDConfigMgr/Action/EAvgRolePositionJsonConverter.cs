using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAvgRolePositionJsonConverter : JsonConverter<EAvgRolePosition>
{
	public override EAvgRolePosition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAvgRolePosition.Center;
		}
		return EAvgRolePositionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAvgRolePosition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
