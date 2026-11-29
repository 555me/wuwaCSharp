using System.Collections.Generic;
using UnrealEngine;

public static class ActivityNewPlayerSupportDefine
{
	public enum ETrialRoleStatus
	{
		Locked,
		Unlocked
	}

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> RoleBgColor = new Dictionary<int, string>
	{
		{ 1205, "dee7df" },
		{ 1302, "c04e4f" },
		{ 1304, "2bb4c3" },
		{ 1505, "2a67de" },
		{ 1603, "cb2f16" }
	};

	public const int TRAIL_ROLE_HELP_ID = 465;

	public const float RECEIVED_TASK_ITEM_ALPHA = 0.6f;

	public const string TRIAL_ROLE_LIST_ITEM_RESOURCE_ID = "TogRoleTrial";

	[StaticVariableRuleIgnore]
	public static readonly FColor FinishTaskTextColor = FColor.FromHex("6586c1");

	[StaticVariableRuleIgnore]
	public static readonly FColor NormalTaskTextColor = FColor.FromHex("b6e1ff");

	static ActivityNewPlayerSupportDefine()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
	}
}
