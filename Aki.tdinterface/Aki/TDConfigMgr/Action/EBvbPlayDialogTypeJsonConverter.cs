using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EBvbPlayDialogTypeJsonConverter : JsonConverter<EBvbPlayDialogType>
{
	public override EBvbPlayDialogType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBvbPlayDialogType.DungeonBegin;
		}
		return EBvbPlayDialogTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBvbPlayDialogType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
