using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class ERealmBetweenAnimJsonConverter : JsonConverter<ERealmBetweenAnim>
{
	public override ERealmBetweenAnim Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERealmBetweenAnim.AniOpen;
		}
		return ERealmBetweenAnimExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERealmBetweenAnim value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
