using System;

public class SceneTeam : IStaticVariableResetter
{
	public static object Scene;

	public static object All;

	public static object Local;

	public static object Cur;

	static SceneTeam()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Scene = new object();
		All = new object();
		Local = new object();
		Cur = new object();
	}

	public static void ResetStaticDefaultValue()
	{
		Scene = null;
		All = null;
		Local = null;
		Cur = null;
	}
}
