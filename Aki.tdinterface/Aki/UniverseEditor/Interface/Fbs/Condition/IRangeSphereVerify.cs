using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IRangeSphereVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyUnionAction _003C1_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IVectorInfoVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)6, val, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TOnlinePlayerConditionTargetVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)10, (short)12, val3, false) && verifier.VerifyVectorOfData(tablePos, (short)14, 4uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false))
				{
					return verifier.VerifyTableEnd(tablePos);
				}
			}
		}
		return false;
	}
}
