using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.VehicleStream;

public class EMoveCheckResultJsonConverter : JsonConverter<EMoveCheckResult>
{
	public override EMoveCheckResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMoveCheckResult.None;
		}
		return EMoveCheckResultExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMoveCheckResult value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
