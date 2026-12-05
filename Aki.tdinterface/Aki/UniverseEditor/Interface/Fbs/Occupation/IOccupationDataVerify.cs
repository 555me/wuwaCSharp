using System.Runtime.CompilerServices;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public static class IOccupationDataVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyVectorOfStrings(tablePos, (short)4, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IOccupationExportConfigVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyVectorOfTables(tablePos, (short)6, val, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IAreaExportDataVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyVectorOfTables(tablePos, (short)10, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = ISilentAreaExportDataVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyVectorOfTables(tablePos, (short)12, val5, false) && verifier.VerifyString(tablePos, (short)14, false) && verifier.VerifyString(tablePos, (short)16, false) && verifier.VerifyString(tablePos, (short)18, false) && verifier.VerifyVectorOfStrings(tablePos, (short)20, false) && verifier.VerifyVectorOfStrings(tablePos, (short)22, false))
					{
						return verifier.VerifyTableEnd(tablePos);
					}
				}
			}
		}
		return false;
	}
}
