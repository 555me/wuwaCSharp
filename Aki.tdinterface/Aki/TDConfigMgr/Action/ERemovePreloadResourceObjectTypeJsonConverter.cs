using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERemovePreloadResourceObjectTypeJsonConverter : JsonConverter<ERemovePreloadResourceObjectType>
{
	public override ERemovePreloadResourceObjectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
		}
		return ERemovePreloadResourceObjectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERemovePreloadResourceObjectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
