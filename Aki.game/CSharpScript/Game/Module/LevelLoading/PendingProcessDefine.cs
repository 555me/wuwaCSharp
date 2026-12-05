using System;

namespace CSharpScript.Game.Module.LevelLoading;

public class PendingProcessDefine : IStaticVariableResetter
{
	public static int Id;

	static PendingProcessDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Id = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		Id = 0;
	}
}
