using System;
using UnrealEngine;

public class TowerData : IStaticVariableResetter
{
	public const int LOW_RISK_DIFFICULTY = 1;

	public const int HIGH_RISK_DIFFICULTY = 2;

	public const int VARIATION_RISK_DIFFICULTY = 3;

	public const int OVERLOCK_RISK_DIFFICULTY = 4;

	public const string HIGH_COLOR = "FFE361";

	public const string LOW_COLOR = "FFBD77";

	public const string NONE_COLOR = "B11515";

	public const string RED_COLOR = "E2524C";

	public static Nullable highColor;

	public static Nullable lowColor;

	public static Nullable noneColor;

	public static Nullable redColor;

	public const int HIGH_COST = 4;

	public const int TOWER_TEAM_MAX_NUMBER = 3;

	static TowerData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		highColor = FColor.FromHex("FFE361");
		lowColor = FColor.FromHex("FFBD77");
		noneColor = FColor.FromHex("B11515");
		redColor = FColor.FromHex("E2524C");
	}

	public static void ResetStaticDefaultValue()
	{
		highColor = null;
		lowColor = null;
		noneColor = null;
		redColor = null;
	}
}
