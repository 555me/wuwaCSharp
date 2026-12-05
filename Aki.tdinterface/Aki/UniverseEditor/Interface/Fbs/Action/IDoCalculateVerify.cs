using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDoCalculateVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyUnionAction _003C0_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyUnionAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyUnionAction val2 = TVarValueVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyUnion(tablePos, (short)4, (short)6, val, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TVarValueVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)10, (short)12, val3, false) && verifier.VerifyString(tablePos, (short)14, false))
				{
					return verifier.VerifyTableEnd(tablePos);
				}
			}
		}
		return false;
	}
}
