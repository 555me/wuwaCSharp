using System;

public class NpcMatHandleInfo : IStaticVariableResetter
{
	private static int IdGenerator;

	public int Id = ++IdGenerator;

	public EMatDataType Type;

	public int Handle;

	static NpcMatHandleInfo()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IdGenerator = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		IdGenerator = 0;
	}
}
