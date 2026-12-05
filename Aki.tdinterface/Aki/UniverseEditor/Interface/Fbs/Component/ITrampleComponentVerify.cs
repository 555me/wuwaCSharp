using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITrampleComponentVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;

		public static VerifyUnionAction _003C4_003E__Verify;

		public static VerifyTableAction _003C5_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected Obj, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IConditionGroupVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)6, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = ITrampleRayDetectionVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)8, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IEntityMatchVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)10, val5, false) && verifier.VerifyVectorOfData(tablePos, (short)12, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)20, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IEnterLeaveRadiusVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)24, val7, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false))
						{
							VerifyUnionAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyUnionAction val10 = TTrampleTipOptionVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyUnion(tablePos, (short)28, (short)30, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C5_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IActionInfoVerify.Verify;
									_003C_003EO._003C5_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyVectorOfTables(tablePos, (short)32, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C5_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IActionInfoVerify.Verify;
										_003C_003EO._003C5_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyVectorOfTables(tablePos, (short)34, val13, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false))
									{
										return verifier.VerifyTableEnd(tablePos);
									}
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
