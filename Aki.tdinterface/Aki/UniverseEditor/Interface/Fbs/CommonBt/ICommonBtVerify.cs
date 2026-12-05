using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public static class ICommonBtVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyVectorOfStrings(tablePos, (short)6, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false) && verifier.VerifyVectorOfStrings(tablePos, (short)10, false) && verifier.VerifyField(tablePos, (short)12, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)14, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)18, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = ICommonBtTreeVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)20, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = ICommonBtPlaceholderVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyVectorOfTables(tablePos, (short)22, val3, false) && verifier.VerifyField(tablePos, (short)24, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)28, false) && verifier.VerifyString(tablePos, (short)30, false) && verifier.VerifyString(tablePos, (short)32, false) && verifier.VerifyField(tablePos, (short)34, 1uL, 1uL, false))
				{
					return verifier.VerifyTableEnd(tablePos);
				}
			}
		}
		return false;
	}
}
