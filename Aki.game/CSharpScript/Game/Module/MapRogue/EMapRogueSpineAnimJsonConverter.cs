using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.MapRogue;

public class EMapRogueSpineAnimJsonConverter : JsonConverter<EMapRogueSpineAnim>
{
	public override EMapRogueSpineAnim Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMapRogueSpineAnim.Idle;
		}
		return EMapRogueSpineAnimExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMapRogueSpineAnim value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
