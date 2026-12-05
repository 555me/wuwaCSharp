using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetFlowTemplateVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;

		public static VerifyTableAction _003C4_003E__Verify;

		public static VerifyTableAction _003C5_003E__Verify;

		public static VerifyUnionAction _003C6_003E__Verify;

		public static VerifyTableAction _003C7_003E__Verify;

		public static VerifyTableAction _003C8_003E__Verify;

		public static VerifyTableAction _003C9_003E__Verify;

		public static VerifyTableAction _003C10_003E__Verify;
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
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IFlowTemplateModeVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)6, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IPosAndRotVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)8, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = ISetCameraAnimVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)10, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IVectorInfoVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)12, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C3_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IVectorInfoVerify.Verify;
								_003C_003EO._003C3_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)14, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C4_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = ICameraPosAndRotVerify.Verify;
									_003C_003EO._003C4_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)16, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C5_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = ICameraSettingVerify.Verify;
										_003C_003EO._003C5_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)18, val13, false) && verifier.VerifyField(tablePos, (short)20, 1uL, 1uL, false))
									{
										VerifyUnionAction val15 = _003C_003EO._003C6_003E__Verify;
										if (val15 == null)
										{
											VerifyUnionAction val16 = TShowTalkCameraMotionVerify.Verify;
											_003C_003EO._003C6_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyUnion(tablePos, (short)20, (short)22, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C7_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IFlowTemplateBlurTransitionEffectVerify.Verify;
												_003C_003EO._003C7_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)24, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C8_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = IFlowActorIndexDataVerify.Verify;
													_003C_003EO._003C8_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyVectorOfTables(tablePos, (short)26, val19, false))
												{
													VerifyTableAction val21 = _003C_003EO._003C9_003E__Verify;
													if (val21 == null)
													{
														VerifyTableAction val22 = IFlowTemplateInitialLookAtVerify.Verify;
														_003C_003EO._003C9_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyVectorOfTables(tablePos, (short)28, val21, false))
													{
														VerifyTableAction val23 = _003C_003EO._003C10_003E__Verify;
														if (val23 == null)
														{
															VerifyTableAction val24 = IActorVisibilityVerify.Verify;
															_003C_003EO._003C10_003E__Verify = val24;
															val23 = val24;
														}
														if (verifier.VerifyVectorOfTables(tablePos, (short)30, val23, false) && verifier.VerifyField(tablePos, (short)32, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)34, 1uL, 1uL, false))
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
