using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundUiPrefabBlackScreenWhiteTextConverter : JsonConverter<IFadeBackgroundUiPrefabBlackScreenWhiteText>
{
	public override IFadeBackgroundUiPrefabBlackScreenWhiteText? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundUiPrefabBlackScreenWhiteText.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundUiPrefabBlackScreenWhiteText_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundUiPrefabBlackScreenWhiteText value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
