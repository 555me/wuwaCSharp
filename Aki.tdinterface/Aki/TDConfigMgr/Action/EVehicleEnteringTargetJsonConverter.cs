using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVehicleEnteringTargetJsonConverter : JsonConverter<EVehicleEnteringTarget>
{
	public override EVehicleEnteringTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVehicleEnteringTarget.Player;
		}
		return EVehicleEnteringTargetExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVehicleEnteringTarget value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
