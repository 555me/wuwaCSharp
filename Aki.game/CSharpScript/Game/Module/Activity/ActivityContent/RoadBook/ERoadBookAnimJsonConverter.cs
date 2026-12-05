using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class ERoadBookAnimJsonConverter : JsonConverter<ERoadBookAnim>
{
	public override ERoadBookAnim Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoadBookAnim.AniOpen;
		}
		return ERoadBookAnimExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoadBookAnim value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
