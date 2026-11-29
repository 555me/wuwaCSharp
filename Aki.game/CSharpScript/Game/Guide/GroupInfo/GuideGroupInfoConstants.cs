using System;

namespace CSharpScript.Game.Guide.GroupInfo;

public class GuideGroupInfoConstants : IStaticVariableResetter
{
	public static string[] stateDesc;

	static GuideGroupInfoConstants()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		stateDesc = new string[5] { "Init", "Opening", "Executing", "Pending", "Finishing" };
	}

	public static void ResetStaticDefaultValue()
	{
		stateDesc = null;
	}
}
