using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class ReadonlyMemberTest
{
	public static readonly int TagIdByIndexer = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.蓄力斩.上升"];

	public static readonly int LiteralInt = 42;

	public static readonly int CallInitInt = GenId();

	public static readonly TestClass ReadonlyRefObj = new TestClass();

	public static readonly IReadOnlyList<int> ReadonlyIntList = new List<int> { 1, 2, 3 };

	public static readonly IReadOnlyList<FName> ReadonlyFNameList = new List<FName>();

	public static readonly IReadOnlyDictionary<FName, string> ReadonlyFNameDict = new Dictionary<FName, string>();

	public static readonly IReadOnlyList<TestClass> ReadonlyRefList = new List<TestClass>();

	public static readonly List<int> MutableList = new List<int> { 1, 2, 3 };

	public static int GenId()
	{
		return 1;
	}
}
