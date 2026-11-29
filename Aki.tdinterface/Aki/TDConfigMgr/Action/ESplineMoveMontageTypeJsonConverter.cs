using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESplineMoveMontageTypeJsonConverter : JsonConverter<ESplineMoveMontageType>
{
	public override ESplineMoveMontageType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESplineMoveMontageType.ThreeStageMontage;
		}
		return ESplineMoveMontageTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESplineMoveMontageType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
