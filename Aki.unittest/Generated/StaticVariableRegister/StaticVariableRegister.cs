using System;
using CSharpScript.UnitTest;

namespace Generated.StaticVariableRegister;

public static class StaticVariableRegister
{
	public static bool CreateAllStaticDefaultValue()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		MemoryStat val = new MemoryStat(MemoryStatTagDefine.kCreateStaticVar);
		try
		{
			CorrectFullImplementationTest.CreateStaticDefaultValue();
			Entity.CreateStaticDefaultValue();
			ForbiddenCallInCtorTest.CreateStaticDefaultValue();
			IgnoredMemberTest.CreateStaticDefaultValue();
			MissingResetMemberTest.CreateStaticDefaultValue();
			MultipleRegisterTest.CreateStaticDefaultValue();
			NoResetMethodTest.CreateStaticDefaultValue();
			NotRegisteredTest.CreateStaticDefaultValue();
			PropertyTest.CreateStaticDefaultValue();
			RefTypeResetWithNewTest.CreateStaticDefaultValue();
			StaticInitInCtorTest.CreateStaticDefaultValue();
			ValueTypeResetTest.CreateStaticDefaultValue();
			return true;
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public static bool ResetAllStaticDefaultValue()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		MemoryStat val = new MemoryStat(MemoryStatTagDefine.kResetAllStaticFields);
		try
		{
			ValueTypeResetTest.ResetStaticDefaultValue();
			StaticInitInCtorTest.ResetStaticDefaultValue();
			RefTypeResetWithNewTest.ResetStaticDefaultValue();
			PropertyTest.ResetStaticDefaultValue();
			NotRegisteredTest.ResetStaticDefaultValue();
			NoResetMethodTest.ResetStaticDefaultValue();
			MultipleRegisterTest.ResetStaticDefaultValue();
			MissingResetMemberTest.ResetStaticDefaultValue();
			IgnoredMemberTest.ResetStaticDefaultValue();
			ForbiddenCallInCtorTest.ResetStaticDefaultValue();
			Entity.ResetStaticDefaultValue();
			CorrectFullImplementationTest.ResetStaticDefaultValue();
			return true;
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
