using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class PropertyTest : IStaticVariableResetter
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static int IntProp__BackingField;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static int IntPropNonDefault__BackingField;

	public static int IntProp
	{
		[CompilerGenerated]
		get
		{
			return IntProp__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IntProp__BackingField = value;
		}
	}

	public static int IntPropNonDefault
	{
		[CompilerGenerated]
		get
		{
			return IntPropNonDefault__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IntPropNonDefault__BackingField = value;
		}
	}

	static PropertyTest()
	{
		IntProp__BackingField = 0;
		IntPropNonDefault__BackingField = 99;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IntProp = 10;
	}

	public static void ResetStaticDefaultValue()
	{
		IntProp = 0;
	}
}
