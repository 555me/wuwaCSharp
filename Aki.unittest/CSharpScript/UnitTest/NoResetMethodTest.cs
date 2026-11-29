using System;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class NoResetMethodTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	static NoResetMethodTest()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Obj = new TestClass();
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
