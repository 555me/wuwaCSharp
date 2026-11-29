using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class EPsActivityEndActivityOutcomeJsonConverter : JsonConverter<EPsActivityEndActivityOutcome>
{
	public override EPsActivityEndActivityOutcome Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPsActivityEndActivityOutcome.Completed;
		}
		return EPsActivityEndActivityOutcomeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPsActivityEndActivityOutcome value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
