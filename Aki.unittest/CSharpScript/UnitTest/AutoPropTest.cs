using System;

namespace CSharpScript.UnitTest;

[StaticVariableRuleIgnore]
public class AutoPropTest
{
	[StaticVariableRuleIgnore]
	public static TestClass ObjInternal;

	private static int VarResetInternal;

	public static TestClass Obj
	{
		get
		{
			return ObjInternal;
		}
		set
		{
			ObjInternal = value;
		}
	}

	public static int VarReset
	{
		get
		{
			return VarResetInternal;
		}
		set
		{
			VarResetInternal = value;
		}
	}

	public static TestClass AutoProp { get; set; }

	static AutoPropTest()
	{
		VarResetInternal = 0;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		VarResetInternal = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		VarResetInternal = 0;
	}
}
