using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchRoleAnimStateJsonConverter : JsonConverter<EDropCatchRoleAnimState>
{
	public override EDropCatchRoleAnimState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchRoleAnimState.IdleBowlLeft;
		}
		return EDropCatchRoleAnimStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchRoleAnimState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
