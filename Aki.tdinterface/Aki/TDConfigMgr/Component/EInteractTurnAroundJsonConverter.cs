using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInteractTurnAroundJsonConverter : JsonConverter<EInteractTurnAround>
{
	public override EInteractTurnAround Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractTurnAround.FaceEachOther;
		}
		return EInteractTurnAroundExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractTurnAround value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
