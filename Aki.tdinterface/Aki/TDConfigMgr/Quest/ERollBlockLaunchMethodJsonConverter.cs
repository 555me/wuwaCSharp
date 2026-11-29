using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERollBlockLaunchMethodJsonConverter : JsonConverter<ERollBlockLaunchMethod>
{
	public override ERollBlockLaunchMethod Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERollBlockLaunchMethod.Interact;
		}
		return ERollBlockLaunchMethodExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERollBlockLaunchMethod value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
