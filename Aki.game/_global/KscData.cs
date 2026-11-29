using UnrealEngine;

[StaticVariableRuleIgnore]
public static class KscData
{
	public static readonly FName landFireRemoveReason = FNameUtil.GetDynamicFName("LandFireRemove").Value;

	public static readonly FName[] kscEntityRemoveReasonList = new FName[5]
	{
		KscEntityRemoveReason.Dead,
		KscEntityRemoveReason.WorldKill,
		KscEntityRemoveReason.Coin,
		KscEntityRemoveReason.CombatDirty,
		KscEntityRemoveReason.Destroy
	};

	static KscData()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
	}
}
