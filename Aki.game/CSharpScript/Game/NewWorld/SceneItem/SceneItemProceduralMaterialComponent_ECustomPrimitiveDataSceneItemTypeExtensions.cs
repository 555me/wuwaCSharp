using System;

namespace CSharpScript.Game.NewWorld.SceneItem;

public static class SceneItemProceduralMaterialComponent_ECustomPrimitiveDataSceneItemTypeExtensions
{
	public static string ToEnumString(this SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType value)
	{
		if (value == SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair)
		{
			return "Chair";
		}
		return value.ToString();
	}

	public static SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair;
			return false;
		}
		if (name == "Chair")
		{
			value = SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair;
			return true;
		}
		value = SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Chair" };
	}

	public static SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType[] GetValues()
	{
		return new SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Chair" };
	}
}
