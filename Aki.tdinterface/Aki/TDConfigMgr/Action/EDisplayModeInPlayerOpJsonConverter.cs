using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDisplayModeInPlayerOpJsonConverter : JsonConverter<EDisplayModeInPlayerOp>
{
	public override EDisplayModeInPlayerOp Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDisplayModeInPlayerOp.ShowUi;
		}
		return EDisplayModeInPlayerOpExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDisplayModeInPlayerOp value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
