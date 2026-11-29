using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IRandomVarVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyUnionAction _003C0_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyUnionAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyUnionAction val2 = TVarRefVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyUnion(tablePos, (short)4, (short)6, val, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TVarRefVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)8, (short)10, val3, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false))
				{
					VerifyUnionAction val5 = _003C_003EO._003C0_003E__Verify;
					if (val5 == null)
					{
						VerifyUnionAction val6 = TVarRefVerify.Verify;
						_003C_003EO._003C0_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyUnion(tablePos, (short)12, (short)14, val5, false))
					{
						return verifier.VerifyTableEnd(tablePos);
					}
				}
			}
		}
		return false;
	}
}
