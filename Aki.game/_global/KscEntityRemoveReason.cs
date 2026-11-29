using UnrealEngine;

[StaticVariableRuleIgnore]
public class KscEntityRemoveReason
{
	public static readonly FName Dead = FNameUtil.GetDynamicFName("Dead").Value;

	public static readonly FName WorldKill = FNameUtil.GetDynamicFName("WorldKill").Value;

	public static readonly FName Arrival = FNameUtil.GetDynamicFName("Arrival").Value;

	public static readonly FName Coin = FNameUtil.GetDynamicFName("Coin").Value;

	public static readonly FName LandFire = KscData.landFireRemoveReason;

	public static readonly FName CombatDirty = FNameUtil.GetDynamicFName("CombatDirty").Value;

	public static readonly FName Destroy = FNameUtil.GetDynamicFName("Destroy").Value;

	static KscEntityRemoveReason()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
	}
}
