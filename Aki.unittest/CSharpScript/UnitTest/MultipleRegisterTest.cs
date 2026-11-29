using System;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class MultipleRegisterTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	static MultipleRegisterTest()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Obj = new TestClass();
	}

	public static void ResetStaticDefaultValue()
	{
		Obj = null;
	}
}
