using System;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class IgnoredMemberTest : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	public static TestClass? IgnoredObj;

	public static TestClass? ManagedObj;

	static IgnoredMemberTest()
	{
		IgnoredObj = new TestClass();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ManagedObj = new TestClass();
	}

	public static void ResetStaticDefaultValue()
	{
		ManagedObj = null;
	}
}
