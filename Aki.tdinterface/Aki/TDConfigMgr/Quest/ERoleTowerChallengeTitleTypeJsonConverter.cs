using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERoleTowerChallengeTitleTypeJsonConverter : JsonConverter<ERoleTowerChallengeTitleType>
{
	public override ERoleTowerChallengeTitleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoleTowerChallengeTitleType.KillProgress;
		}
		return ERoleTowerChallengeTitleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoleTowerChallengeTitleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
