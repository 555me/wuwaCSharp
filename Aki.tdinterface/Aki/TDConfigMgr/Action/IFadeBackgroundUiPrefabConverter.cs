using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundUiPrefabConverter : JsonConverter<IFadeBackgroundUiPrefab>
{
	public override IFadeBackgroundUiPrefab? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundUiPrefab.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundUiPrefab_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundUiPrefab value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
