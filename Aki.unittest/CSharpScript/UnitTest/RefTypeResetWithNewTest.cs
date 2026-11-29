using System;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class RefTypeResetWithNewTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	static RefTypeResetWithNewTest()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Obj = new TestClass();
	}

	public static void ResetStaticDefaultValue()
	{
		Obj = new TestClass();
	}
}
