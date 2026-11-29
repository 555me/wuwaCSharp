using System;
using System.Collections.Generic;

public class PhantomBattleConfigDefine : IStaticVariableResetter
{
	public const int COST3 = 3;

	public const int COST1 = 1;

	public static List<int>? COSTLIST;

	static PhantomBattleConfigDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void ResetStaticDefaultValue()
	{
		COSTLIST = null;
	}

	public static void CreateStaticDefaultValue()
	{
		COSTLIST = new List<int> { 1, 3, 4 };
	}
}
