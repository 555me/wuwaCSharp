namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class NotRegisteredTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	public static void CreateStaticDefaultValue()
	{
		Obj = new TestClass();
	}

	public static void ResetStaticDefaultValue()
	{
		Obj = null;
	}
}
