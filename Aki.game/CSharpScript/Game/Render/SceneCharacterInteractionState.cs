namespace CSharpScript.Game.Render;

internal static class SceneCharacterInteractionState
{
	public const string AdditionalMechTagName = "角色.机甲通用.标记.主控机甲";

	public const string AdditionalMechFlyTagName = "行为状态.动作状态.机甲喷射飞行";

	public const string AdditionalMechSprintTagName = "行为状态.动作状态.机甲喷射飞行.冲刺状态";

	public static bool IsAdditionalMech(BaseTagComponent? tagComponent)
	{
		if (tagComponent != null && GameplayTagDefine.EGameplayTagId.TryGetValue("角色.机甲通用.标记.主控机甲", out var value))
		{
			return tagComponent.HasTag(value);
		}
		return false;
	}

	public static bool IsAdditionalMechFlying(BaseTagComponent? tagComponent)
	{
		if (tagComponent != null && GameplayTagDefine.EGameplayTagId.TryGetValue("行为状态.动作状态.机甲喷射飞行", out var value))
		{
			return tagComponent.HasTag(value);
		}
		return false;
	}

	public static bool IsAdditionalMechSprinting(BaseTagComponent? tagComponent)
	{
		if (tagComponent != null && GameplayTagDefine.EGameplayTagId.TryGetValue("行为状态.动作状态.机甲喷射飞行.冲刺状态", out var value))
		{
			return tagComponent.HasTag(value);
		}
		return false;
	}
}
