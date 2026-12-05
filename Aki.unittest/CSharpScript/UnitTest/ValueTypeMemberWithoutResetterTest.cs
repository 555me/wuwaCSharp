namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public static class ValueTypeMemberWithoutResetterTest
{
	private static int IntNonDefault = 1;

	private static bool BoolNonDefault = true;

	private static string StringNonDefault = "hello";

	private static int IntConfig = GameplayTagDefine.EGameplayTagId["test"];

	private static int IntDefault = 0;

	private static bool BoolNoInit;

	private static string StringEmpty = string.Empty;

	private static int? NullableIntNull = null;
}
