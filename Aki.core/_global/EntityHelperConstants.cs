using UnrealEngine;

public static class EntityHelperConstants
{
	[StaticVariableRuleIgnore]
	public static readonly FName[] GlobalEntityTypeQueryName = new FName[9]
	{
		FName.op_Implicit("NormalEntity"),
		FName.op_Implicit("NormalEntityAlwaysTickGroup"),
		FName.op_Implicit("NormalEntityAlwaysTickWhitoutNotRenderedGroup"),
		FName.op_Implicit("MoveSceneItemEntity"),
		FName.op_Implicit("SimpleNpcEntity"),
		FName.op_Implicit("NormalNpcEntity"),
		FName.op_Implicit("CharacterEntity"),
		FName.op_Implicit("BossEntity"),
		FName.op_Implicit("PlayerAlwaysTickGroup")
	};

	static EntityHelperConstants()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
	}
}
