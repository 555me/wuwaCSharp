using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffQuestionResultJsonConfigConverter : JsonConverter<ISheriffQuestionResultJsonConfig>
{
	public override ISheriffQuestionResultJsonConfig? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return JsonSerializer.Deserialize<SheriffQuestionResultJsonConfig>(ref reader, options);
	}

	public override void Write(Utf8JsonWriter writer, ISheriffQuestionResultJsonConfig value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, (SheriffQuestionResultJsonConfig)value, options);
	}
}
