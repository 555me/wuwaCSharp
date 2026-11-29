using System;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class ValueTypeResetTest : IStaticVariableResetter
{
	public static int IntValue;

	public static bool BoolValue;

	public static string StringValue;

	public static int? NullableInt;

	static ValueTypeResetTest()
	{
		IntValue = 0;
		BoolValue = false;
		StringValue = string.Empty;
		NullableInt = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IntValue = 100;
		BoolValue = true;
		StringValue = "active";
		NullableInt = 42;
	}

	public static void ResetStaticDefaultValue()
	{
		IntValue = 0;
		BoolValue = false;
		StringValue = string.Empty;
		NullableInt = null;
	}
}
