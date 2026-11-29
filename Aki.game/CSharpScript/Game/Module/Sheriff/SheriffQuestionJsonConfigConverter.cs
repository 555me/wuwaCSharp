using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffQuestionJsonConfigConverter : JsonConverter<ISheriffQuestionJsonConfig>
{
	public override ISheriffQuestionJsonConfig? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return JsonSerializer.Deserialize<SheriffQuestionJsonConfig>(ref reader, options);
	}

	public override void Write(Utf8JsonWriter writer, ISheriffQuestionJsonConfig value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, (SheriffQuestionJsonConfig)value, options);
	}
}
