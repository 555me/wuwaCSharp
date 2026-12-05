using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INpcUiInteractOnShopNewVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyUnionAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false))
		{
			VerifyUnionAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyUnionAction val2 = TMontageConfigVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyUnion(tablePos, (short)6, (short)8, val, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TMontageConfigVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)10, (short)12, val3, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false))
				{
					VerifyUnionAction val5 = _003C_003EO._003C0_003E__Verify;
					if (val5 == null)
					{
						VerifyUnionAction val6 = TMontageConfigVerify.Verify;
						_003C_003EO._003C0_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyUnion(tablePos, (short)14, (short)16, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C1_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IPlayFlowVerify.Verify;
							_003C_003EO._003C1_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)18, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C1_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IPlayFlowVerify.Verify;
								_003C_003EO._003C1_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)20, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C1_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IPlayFlowVerify.Verify;
									_003C_003EO._003C1_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)22, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C1_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IPlayFlowVerify.Verify;
										_003C_003EO._003C1_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)24, val13, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false))
									{
										VerifyUnionAction val15 = _003C_003EO._003C0_003E__Verify;
										if (val15 == null)
										{
											VerifyUnionAction val16 = TMontageConfigVerify.Verify;
											_003C_003EO._003C0_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyUnion(tablePos, (short)26, (short)28, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C1_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IPlayFlowVerify.Verify;
												_003C_003EO._003C1_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)30, val17, false))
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
			}
		}
		return false;
	}
}
