using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IQuestFailedConditionVerify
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

		public static VerifyTableAction _003C6_003E__Verify;

		public static VerifyTableAction _003C7_003E__Verify;

		public static VerifyTableAction _003C8_003E__Verify;

		public static VerifyTableAction _003C9_003E__Verify;

		public static VerifyTableAction _003C10_003E__Verify;

		public static VerifyTableAction _003C11_003E__Verify;

		public static VerifyTableAction _003C12_003E__Verify;

		public static VerifyTableAction _003C13_003E__Verify;

		public static VerifyTableAction _003C14_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected Obj, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected Obj, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected Obj, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected Obj, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected Obj, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected Obj, but got Unknown
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = ITimerConfigVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)4, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = ITimeRangeVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)6, val3, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)10, false) && verifier.VerifyString(tablePos, (short)12, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)20, 1uL, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)22, 4uL, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IRangeLimitingConditionVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)24, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IEntityDistanceLimitingConditionVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)26, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IQuestFailedConditionEntityAlertVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)28, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C5_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IQuestFailedConditionEntityDeathVerify.Verify;
									_003C_003EO._003C5_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)30, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C6_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IQuestFailedConditionEntityStateVerify.Verify;
										_003C_003EO._003C6_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)32, val13, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C7_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = ISneakPlayConditionVerify.Verify;
											_003C_003EO._003C7_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyTable(tablePos, (short)34, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C8_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IQuestFailedConditionPlayerMotionStateVerify.Verify;
												_003C_003EO._003C8_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)36, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C9_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = IQuestFailedConditionPlayerMovementModeVerify.Verify;
													_003C_003EO._003C9_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyTable(tablePos, (short)38, val19, false))
												{
													VerifyTableAction val21 = _003C_003EO._003C10_003E__Verify;
													if (val21 == null)
													{
														VerifyTableAction val22 = ICheckDataLayerVerify.Verify;
														_003C_003EO._003C10_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyTable(tablePos, (short)40, val21, false))
													{
														VerifyTableAction val23 = _003C_003EO._003C11_003E__Verify;
														if (val23 == null)
														{
															VerifyTableAction val24 = IFailedTeleportVerify.Verify;
															_003C_003EO._003C11_003E__Verify = val24;
															val23 = val24;
														}
														if (verifier.VerifyTable(tablePos, (short)42, val23, false))
														{
															VerifyTableAction val25 = _003C_003EO._003C12_003E__Verify;
															if (val25 == null)
															{
																VerifyTableAction val26 = IAddTimeConfigVerify.Verify;
																_003C_003EO._003C12_003E__Verify = val26;
																val25 = val26;
															}
															if (verifier.VerifyTable(tablePos, (short)44, val25, false))
															{
																VerifyTableAction val27 = _003C_003EO._003C13_003E__Verify;
																if (val27 == null)
																{
																	VerifyTableAction val28 = ICompareVarConditionInQuestFailedVerify.Verify;
																	_003C_003EO._003C13_003E__Verify = val28;
																	val27 = val28;
																}
																if (verifier.VerifyTable(tablePos, (short)46, val27, false))
																{
																	VerifyTableAction val29 = _003C_003EO._003C14_003E__Verify;
																	if (val29 == null)
																	{
																		VerifyTableAction val30 = IRecallFishingBoatVerify.Verify;
																		_003C_003EO._003C14_003E__Verify = val30;
																		val29 = val30;
																	}
																	if (verifier.VerifyTable(tablePos, (short)48, val29, false) && verifier.VerifyField(tablePos, (short)50, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)52, 1uL, 1uL, false))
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
				}
			}
		}
		return false;
	}
}
