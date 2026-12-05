using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.WuwaGo;

public class EGameplayEntityStateJsonConverter : JsonConverter<EGameplayEntityState>
{
	public override EGameplayEntityState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGameplayEntityState.Locked;
		}
		return EGameplayEntityStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGameplayEntityState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
