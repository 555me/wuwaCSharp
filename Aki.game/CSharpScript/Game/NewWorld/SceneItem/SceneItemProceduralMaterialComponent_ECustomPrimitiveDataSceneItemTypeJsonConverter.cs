using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemProceduralMaterialComponent_ECustomPrimitiveDataSceneItemTypeJsonConverter : JsonConverter<SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType>
{
	public override SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair;
		}
		return SceneItemProceduralMaterialComponent_ECustomPrimitiveDataSceneItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
