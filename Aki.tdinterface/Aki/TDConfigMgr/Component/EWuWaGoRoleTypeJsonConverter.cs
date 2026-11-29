using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EWuWaGoRoleTypeJsonConverter : JsonConverter<EWuWaGoRoleType>
{
	public override EWuWaGoRoleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWuWaGoRoleType.AircraftSoldiers;
		}
		return EWuWaGoRoleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWuWaGoRoleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
