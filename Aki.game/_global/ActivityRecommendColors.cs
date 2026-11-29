using System;
using UnrealEngine;

public class ActivityRecommendColors : IStaticVariableResetter
{
	private const string YELLOW_COLOR = "8D784C";

	public static Nullable RecommendYellowColor;

	private const string BLUE_COLOR = "476188";

	public static Nullable RecommendBlueColor;

	private const string GREEN_COLOR = "4A6256";

	public static Nullable RecommendGreenColor;

	static ActivityRecommendColors()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		RecommendYellowColor = FColor.FromHex("8D784C");
		RecommendBlueColor = FColor.FromHex("476188");
		RecommendGreenColor = FColor.FromHex("4A6256");
	}

	public static void ResetStaticDefaultValue()
	{
		RecommendYellowColor = null;
		RecommendBlueColor = null;
		RecommendGreenColor = null;
	}
}
