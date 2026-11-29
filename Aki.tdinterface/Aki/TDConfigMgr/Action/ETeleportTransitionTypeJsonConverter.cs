using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETeleportTransitionTypeJsonConverter : JsonConverter<ETeleportTransitionType>
{
	public override ETeleportTransitionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETeleportTransitionType.PlayMp4;
		}
		return ETeleportTransitionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETeleportTransitionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
