using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IResetPosByPosEntityConverter : JsonConverter<IResetPosByPosEntity>
{
	public override IResetPosByPosEntity? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IResetPosByPosEntity.CreateFromSetValue(JsonSerializer.Deserialize<IResetPosByPosEntity_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IResetPosByPosEntity value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
