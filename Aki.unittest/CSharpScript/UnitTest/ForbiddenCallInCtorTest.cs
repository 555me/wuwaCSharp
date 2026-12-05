namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class ForbiddenCallInCtorTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	public ForbiddenCallInCtorTest()
	{
		CreateStaticDefaultValue();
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
