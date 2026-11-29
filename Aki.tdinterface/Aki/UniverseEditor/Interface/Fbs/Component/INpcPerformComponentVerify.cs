using System.Runtime.CompilerServices;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INpcPerformComponentVerify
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

		public static VerifyTableAction _003C6_003E__Verify;

		public static VerifyUnionAction _003C7_003E__Verify;

		public static VerifyTableAction _003C8_003E__Verify;

		public static VerifyTableAction _003C9_003E__Verify;

		public static VerifyTableAction _003C10_003E__Verify;

		public static VerifyTableAction _003C11_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected Obj, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected Obj, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected Obj, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IBaseRoleNpcPerformVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)6, val, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = INpcHitShowVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)10, val3, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = INpcBumpShowVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)14, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = INpcAwakeShowVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)16, val7, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false))
						{
							VerifyUnionAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyUnionAction val10 = TNpcStandbyShowOptionVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyUnion(tablePos, (short)18, (short)20, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C5_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = INpcPerformOnInteractVerify.Verify;
									_003C_003EO._003C5_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)22, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C6_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IConditionalNpcPerformOnInteractVerify.Verify;
										_003C_003EO._003C6_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyVectorOfTables(tablePos, (short)24, val13, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false))
									{
										VerifyUnionAction val15 = _003C_003EO._003C7_003E__Verify;
										if (val15 == null)
										{
											VerifyUnionAction val16 = TNpcUiInteractOptionVerify.Verify;
											_003C_003EO._003C7_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyUnion(tablePos, (short)26, (short)28, val15, false) && verifier.VerifyVectorOfData(tablePos, (short)30, 1uL, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C8_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = INpcPerformOnMonsterClosebyVerify.Verify;
												_003C_003EO._003C8_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)34, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C9_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = INpcPerformStateVerify.Verify;
													_003C_003EO._003C9_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyTable(tablePos, (short)36, val19, false))
												{
													VerifyTableAction val21 = _003C_003EO._003C10_003E__Verify;
													if (val21 == null)
													{
														VerifyTableAction val22 = INpcDeathInteractVerify.Verify;
														_003C_003EO._003C10_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyTable(tablePos, (short)38, val21, false) && verifier.VerifyField(tablePos, (short)40, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)42, false) && verifier.VerifyField(tablePos, (short)44, 4uL, 4uL, false))
													{
														VerifyTableAction val23 = _003C_003EO._003C11_003E__Verify;
														if (val23 == null)
														{
															VerifyTableAction val24 = INpcDefaultPerformVerify.Verify;
															_003C_003EO._003C11_003E__Verify = val24;
															val23 = val24;
														}
														if (verifier.VerifyTable(tablePos, (short)46, val23, false) && verifier.VerifyVectorOfData(tablePos, (short)48, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)52, 1uL, false) && verifier.VerifyField(tablePos, (short)54, 1uL, 1uL, false))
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
				}
			}
		}
		return false;
	}
}
