using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERoadNetworkNavigationTargetJsonConverter : JsonConverter<ERoadNetworkNavigationTarget>
{
	public override ERoadNetworkNavigationTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoadNetworkNavigationTarget.SceneItem;
		}
		return ERoadNetworkNavigationTargetExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoadNetworkNavigationTarget value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
