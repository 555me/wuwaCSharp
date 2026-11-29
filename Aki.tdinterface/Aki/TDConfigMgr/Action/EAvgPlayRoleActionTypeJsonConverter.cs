using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAvgPlayRoleActionTypeJsonConverter : JsonConverter<EAvgPlayRoleActionType>
{
	public override EAvgPlayRoleActionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAvgPlayRoleActionType.Enter;
		}
		return EAvgPlayRoleActionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAvgPlayRoleActionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
