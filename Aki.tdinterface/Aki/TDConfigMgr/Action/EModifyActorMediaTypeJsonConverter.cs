using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EModifyActorMediaTypeJsonConverter : JsonConverter<EModifyActorMediaType>
{
	public override EModifyActorMediaType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EModifyActorMediaType.ChangeMediaPlayDA;
		}
		return EModifyActorMediaTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EModifyActorMediaType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
