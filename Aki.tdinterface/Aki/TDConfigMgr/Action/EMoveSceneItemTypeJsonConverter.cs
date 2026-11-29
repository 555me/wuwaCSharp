using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMoveSceneItemTypeJsonConverter : JsonConverter<EMoveSceneItemType>
{
	public override EMoveSceneItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMoveSceneItemType.MoveToPoint;
		}
		return EMoveSceneItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMoveSceneItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
