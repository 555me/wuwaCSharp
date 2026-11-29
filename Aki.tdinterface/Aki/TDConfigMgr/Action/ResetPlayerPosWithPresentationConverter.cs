using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ResetPlayerPosWithPresentationConverter : JsonConverter<ResetPlayerPosWithPresentation>
{
	public override ResetPlayerPosWithPresentation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return ResetPlayerPosWithPresentation.CreateFromSetValue(JsonSerializer.Deserialize<ResetPlayerPosWithPresentation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, ResetPlayerPosWithPresentation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
