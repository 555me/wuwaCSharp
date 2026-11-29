using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonDataConstants : IStaticVariableResetter
{
	public const string INSTANCE_LOCK = "ADADAD";

	public static Nullable InstanceLockColor;

	static InstanceDungeonDataConstants()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		InstanceLockColor = FColor.FromHex("ADADAD");
	}

	public static void ResetStaticDefaultValue()
	{
		InstanceLockColor = null;
	}
}
