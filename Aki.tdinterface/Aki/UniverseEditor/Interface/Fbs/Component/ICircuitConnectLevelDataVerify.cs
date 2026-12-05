using System.Runtime.CompilerServices;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICircuitConnectLevelDataVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyUnionAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyUnionAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyUnionAction val2 = TCircuitConnectModeVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyUnion(tablePos, (short)4, (short)6, val, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)10, 4uL, 4uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = ICircuitConnectLinkageGroupVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyVectorOfTables(tablePos, (short)12, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = ICircuitConnectLayoutVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyVectorOfTables(tablePos, (short)14, val5, false))
					{
						return verifier.VerifyTableEnd(tablePos);
					}
				}
			}
		}
		return false;
	}
}
