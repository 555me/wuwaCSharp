using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ILevelAISplinePointVerify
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
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IVectorInfoVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)4, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IVectorInfoVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)6, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C0_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IVectorInfoVerify.Verify;
						_003C_003EO._003C0_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)8, val5, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C0_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IVectorInfoVerify.Verify;
							_003C_003EO._003C0_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)12, val7, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C1_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IActionInfoVerify.Verify;
								_003C_003EO._003C1_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyVectorOfTables(tablePos, (short)20, val9, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C2_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = ILevelAiPointOffsetConfigVerify.Verify;
									_003C_003EO._003C2_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)24, val11, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false))
								{
									return verifier.VerifyTableEnd(tablePos);
								}
							}
						}
					}
				}
			}
		}
		return false;
	}
}
