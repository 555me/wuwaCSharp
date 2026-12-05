using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Define;

public class TowerDefenseEventRemoveReason
{
	public static readonly FName Preview;

	public static readonly FName CombatDirty;

	public static readonly FName Destroy;

	static TowerDefenseEventRemoveReason()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Preview = FNameUtil.GetCheckDynamicFName("Preview");
		CombatDirty = FNameUtil.GetCheckDynamicFName("CombatDirty");
		Destroy = FNameUtil.GetCheckDynamicFName("Destroy");
	}
}
