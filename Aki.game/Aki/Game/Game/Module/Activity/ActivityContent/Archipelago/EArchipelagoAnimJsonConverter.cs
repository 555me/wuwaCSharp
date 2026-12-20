using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class EArchipelagoAnimJsonConverter : JsonConverter<EArchipelagoAnim>
{
	public override EArchipelagoAnim Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EArchipelagoAnim.AniOpen;
		}
		return EArchipelagoAnimExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EArchipelagoAnim value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
