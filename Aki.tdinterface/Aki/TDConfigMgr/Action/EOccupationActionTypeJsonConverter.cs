using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EOccupationActionTypeJsonConverter : JsonConverter<EOccupationActionType>
{
	public override EOccupationActionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EOccupationActionType.Request;
		}
		return EOccupationActionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EOccupationActionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
