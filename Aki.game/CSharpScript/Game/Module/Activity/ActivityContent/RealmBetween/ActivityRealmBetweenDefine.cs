using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class ActivityRealmBetweenDefine : IStaticVariableResetter
{
	public static Dictionary<int, string> RealmBetweenMonsterTexture;

	static ActivityRealmBetweenDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RealmBetweenMonsterTexture = new Dictionary<int, string>
		{
			{ 0, "T_VisionBgA" },
			{ 1, "T_VisionBgB" },
			{ 2, "T_VisionBgC" },
			{ 3, "T_VisionBgD" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		RealmBetweenMonsterTexture = null;
	}
}
