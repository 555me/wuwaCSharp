using System;
using UnrealEngine;

public class MowingTowerColors : IStaticVariableResetter
{
	public static Nullable bgNormalMowingTowerColor;

	public static Nullable bgLockMowingTowerColor;

	public static Nullable bgInfiniteMowingTowerColor;

	public static Nullable normalMowingTowerColor;

	public static Nullable lockMowingTowerColor;

	public static Nullable infiniteMowingTowerColor;

	static MowingTowerColors()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		bgNormalMowingTowerColor = FColor.FromHex("ab9559");
		bgLockMowingTowerColor = FColor.FromHex("757575");
		bgInfiniteMowingTowerColor = FColor.FromHex("e8713f");
		normalMowingTowerColor = FColor.FromHex("cfc48a");
		lockMowingTowerColor = FColor.FromHex("757575");
		infiniteMowingTowerColor = FColor.FromHex("f1ac61");
	}

	public static void ResetStaticDefaultValue()
	{
		bgNormalMowingTowerColor = null;
		bgLockMowingTowerColor = null;
		bgInfiniteMowingTowerColor = null;
		normalMowingTowerColor = null;
		lockMowingTowerColor = null;
		infiniteMowingTowerColor = null;
	}
}
