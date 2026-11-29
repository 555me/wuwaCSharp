namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class StaticInitInCtorTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	public StaticInitInCtorTest()
	{
		Obj = new TestClass();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Obj = null;
	}
}
