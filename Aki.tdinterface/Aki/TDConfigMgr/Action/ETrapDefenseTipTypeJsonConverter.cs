using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETrapDefenseTipTypeJsonConverter : JsonConverter<ETrapDefenseTipType>
{
	public override ETrapDefenseTipType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrapDefenseTipType.OpenNewAreaTip;
		}
		return ETrapDefenseTipTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrapDefenseTipType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
