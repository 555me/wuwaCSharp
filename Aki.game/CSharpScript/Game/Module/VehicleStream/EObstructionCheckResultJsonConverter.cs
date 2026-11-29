using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.VehicleStream;

public class EObstructionCheckResultJsonConverter : JsonConverter<EObstructionCheckResult>
{
	public override EObstructionCheckResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EObstructionCheckResult.None;
		}
		return EObstructionCheckResultExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EObstructionCheckResult value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
