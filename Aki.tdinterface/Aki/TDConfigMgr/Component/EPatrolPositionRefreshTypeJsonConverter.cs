using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPatrolPositionRefreshTypeJsonConverter : JsonConverter<EPatrolPositionRefreshType>
{
	public override EPatrolPositionRefreshType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPatrolPositionRefreshType.NearestSplinePointToPlayer;
		}
		return EPatrolPositionRefreshTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPatrolPositionRefreshType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
