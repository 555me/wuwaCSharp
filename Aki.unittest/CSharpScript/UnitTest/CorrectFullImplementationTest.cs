using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class CorrectFullImplementationTest : IStaticVariableResetter
{
	public static TestClass? Obj;

	public static int IntValue;

	public static bool BoolValue;

	public static string StringValue;

	public static int? NullableInt;

	public static readonly int TagId;

	public static readonly IReadOnlyList<int> IntList;

	public static readonly IReadOnlyList<FName> FNameList;

	static CorrectFullImplementationTest()
	{
		IntValue = 0;
		BoolValue = false;
		StringValue = string.Empty;
		NullableInt = null;
		TagId = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.蓄力斩.上升"];
		IntList = new List<int> { 1, 2, 3 };
		FNameList = new List<FName>();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Obj = new TestClass();
		IntValue = 42;
		BoolValue = true;
		StringValue = "hello";
		NullableInt = 10;
	}

	public static void ResetStaticDefaultValue()
	{
		Obj = null;
		IntValue = 0;
		BoolValue = false;
		StringValue = string.Empty;
		NullableInt = null;
	}
}
