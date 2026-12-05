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
			Entity.CreateStaticDefaultValue();
			StaticInitInCtorTest.CreateStaticDefaultValue();
			ForbiddenCallInCtorTest.CreateStaticDefaultValue();
			NotRegisteredTest.CreateStaticDefaultValue();
			MultipleRegisterTest.CreateStaticDefaultValue();
			NoResetMethodTest.CreateStaticDefaultValue();
			RefTypeResetWithNewTest.CreateStaticDefaultValue();
			MissingResetMemberTest.CreateStaticDefaultValue();
			ValueTypeResetTest.CreateStaticDefaultValue();
			CorrectFullImplementationTest.CreateStaticDefaultValue();
			IgnoredMemberTest.CreateStaticDefaultValue();
			PropertyTest.CreateStaticDefaultValue();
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
			PropertyTest.ResetStaticDefaultValue();
			IgnoredMemberTest.ResetStaticDefaultValue();
			CorrectFullImplementationTest.ResetStaticDefaultValue();
			ValueTypeResetTest.ResetStaticDefaultValue();
			MissingResetMemberTest.ResetStaticDefaultValue();
			RefTypeResetWithNewTest.ResetStaticDefaultValue();
			NoResetMethodTest.ResetStaticDefaultValue();
			MultipleRegisterTest.ResetStaticDefaultValue();
			NotRegisteredTest.ResetStaticDefaultValue();
			ForbiddenCallInCtorTest.ResetStaticDefaultValue();
			StaticInitInCtorTest.ResetStaticDefaultValue();
			Entity.ResetStaticDefaultValue();
			return true;
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
