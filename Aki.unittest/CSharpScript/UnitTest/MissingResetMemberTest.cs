using System;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class MissingResetMemberTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	public static int IntValue;

	static MissingResetMemberTest()
	{
		IntValue = 0;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Obj = new TestClass();
		IntValue = 100;
	}

	public static void ResetStaticDefaultValue()
	{
		Obj = null;
	}
}
