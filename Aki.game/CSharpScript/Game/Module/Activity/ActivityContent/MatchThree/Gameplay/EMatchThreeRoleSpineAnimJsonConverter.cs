using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public class EMatchThreeRoleSpineAnimJsonConverter : JsonConverter<EMatchThreeRoleSpineAnim>
{
	public override EMatchThreeRoleSpineAnim Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMatchThreeRoleSpineAnim.Idle;
		}
		return EMatchThreeRoleSpineAnimExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMatchThreeRoleSpineAnim value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
