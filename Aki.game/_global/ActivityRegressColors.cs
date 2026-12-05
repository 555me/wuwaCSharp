using System;
using UnrealEngine;

public class ActivityRegressColors : IStaticVariableResetter
{
	private const string YELLOW_COLOR = "8D784C";

	public static Nullable RegressYellowColor;

	private const string BLUE_COLOR = "476188";

	public static Nullable RegressBlueColor;

	static ActivityRegressColors()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		RegressYellowColor = FColor.FromHex("8D784C");
		RegressBlueColor = FColor.FromHex("476188");
	}

	public static void ResetStaticDefaultValue()
	{
		RegressYellowColor = null;
		RegressBlueColor = null;
	}
}
