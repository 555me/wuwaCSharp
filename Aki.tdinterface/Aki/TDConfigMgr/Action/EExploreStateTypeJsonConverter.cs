using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EExploreStateTypeJsonConverter : JsonConverter<EExploreStateType>
{
	public override EExploreStateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExploreStateType.TeleControl;
		}
		return EExploreStateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExploreStateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
