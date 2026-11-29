using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IParallelSelectBtNodeVerify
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

		public static VerifyUnionAction _003C9_003E__Verify;

		public static VerifyUnionAction _003C10_003E__Verify;

		public static VerifyTableAction _003C11_003E__Verify;

		public static VerifyTableAction _003C12_003E__Verify;

		public static VerifyTableAction _003C13_003E__Verify;

		public static VerifyTableAction _003C14_003E__Verify;

		public static VerifyTableAction _003C15_003E__Verify;

		public static VerifyTableAction _003C16_003E__Verify;

		public static VerifyTableAction _003C17_003E__Verify;

		public static VerifyTableAction _003C18_003E__Verify;

		public static VerifyTableAction _003C19_003E__Verify;

		public static VerifyTableAction _003C20_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected Obj, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Expected Obj, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected Obj, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected Obj, but got Unknown
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Expected Obj, but got Unknown
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Expected Obj, but got Unknown
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Expected Obj, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected Obj, but got Unknown
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Expected Obj, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected Obj, but got Unknown
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Expected Obj, but got Unknown
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected Obj, but got Unknown
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)8, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IFixProcessorVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)10, val, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IQuestScheduleConfigVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)16, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IInformationViewConfigVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)18, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IInformationBoardConfigVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)20, val7, false) && verifier.VerifyString(tablePos, (short)22, false) && verifier.VerifyString(tablePos, (short)24, false) && verifier.VerifyField(tablePos, (short)26, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = ISaveConfigVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)30, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C5_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IForceClosedRestrictionVerify.Verify;
									_003C_003EO._003C5_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)32, val11, false) && verifier.VerifyVectorOfStrings(tablePos, (short)34, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C6_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = ILogicNodeOccupationVerify.Verify;
										_003C_003EO._003C6_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)36, val13, false) && verifier.VerifyField(tablePos, (short)38, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)40, 1uL, 1uL, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C7_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = IQuestStatisticsVerify.Verify;
											_003C_003EO._003C7_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyTable(tablePos, (short)42, val15, false) && verifier.VerifyField(tablePos, (short)44, 1uL, 1uL, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C8_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IQuestRewardConfigVerify.Verify;
												_003C_003EO._003C8_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)46, val17, false) && verifier.VerifyField(tablePos, (short)48, 1uL, 1uL, false))
											{
												VerifyUnionAction val19 = _003C_003EO._003C9_003E__Verify;
												if (val19 == null)
												{
													VerifyUnionAction val20 = TSpecialGamePlayConfigVerify.Verify;
													_003C_003EO._003C9_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyUnion(tablePos, (short)48, (short)50, val19, false) && verifier.VerifyField(tablePos, (short)52, 1uL, 1uL, false))
												{
													VerifyUnionAction val21 = _003C_003EO._003C10_003E__Verify;
													if (val21 == null)
													{
														VerifyUnionAction val22 = TEnableSystemConfigVerify.Verify;
														_003C_003EO._003C10_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyUnion(tablePos, (short)52, (short)54, val21, false))
													{
														VerifyTableAction val23 = _003C_003EO._003C11_003E__Verify;
														if (val23 == null)
														{
															VerifyTableAction val24 = IWaveConfigVerify.Verify;
															_003C_003EO._003C11_003E__Verify = val24;
															val23 = val24;
														}
														if (verifier.VerifyTable(tablePos, (short)56, val23, false))
														{
															VerifyTableAction val25 = _003C_003EO._003C12_003E__Verify;
															if (val25 == null)
															{
																VerifyTableAction val26 = IDisableTrackAnimVerify.Verify;
																_003C_003EO._003C12_003E__Verify = val26;
																val25 = val26;
															}
															if (verifier.VerifyTable(tablePos, (short)58, val25, false) && verifier.VerifyField(tablePos, (short)60, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)62, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)64, 1uL, 1uL, false))
															{
																VerifyTableAction val27 = _003C_003EO._003C13_003E__Verify;
																if (val27 == null)
																{
																	VerifyTableAction val28 = ILogicProgramSpecialProcessVerify.Verify;
																	_003C_003EO._003C13_003E__Verify = val28;
																	val27 = val28;
																}
																if (verifier.VerifyTable(tablePos, (short)66, val27, false))
																{
																	VerifyTableAction val29 = _003C_003EO._003C14_003E__Verify;
																	if (val29 == null)
																	{
																		VerifyTableAction val30 = IQuestBuffActiveRangeVerify.Verify;
																		_003C_003EO._003C14_003E__Verify = val30;
																		val29 = val30;
																	}
																	if (verifier.VerifyTable(tablePos, (short)68, val29, false))
																	{
																		VerifyTableAction val31 = _003C_003EO._003C15_003E__Verify;
																		if (val31 == null)
																		{
																			VerifyTableAction val32 = ISunSpiritProcessVerify.Verify;
																			_003C_003EO._003C15_003E__Verify = val32;
																			val31 = val32;
																		}
																		if (verifier.VerifyTable(tablePos, (short)70, val31, false))
																		{
																			VerifyTableAction val33 = _003C_003EO._003C16_003E__Verify;
																			if (val33 == null)
																			{
																				VerifyTableAction val34 = ITrackAreaTextVerify.Verify;
																				_003C_003EO._003C16_003E__Verify = val34;
																				val33 = val34;
																			}
																			if (verifier.VerifyTable(tablePos, (short)72, val33, false) && verifier.VerifyField(tablePos, (short)74, 1uL, 1uL, false))
																			{
																				VerifyTableAction val35 = _003C_003EO._003C17_003E__Verify;
																				if (val35 == null)
																				{
																					VerifyTableAction val36 = IDisableSceneMusicVerify.Verify;
																					_003C_003EO._003C17_003E__Verify = val36;
																					val35 = val36;
																				}
																				if (verifier.VerifyTable(tablePos, (short)76, val35, false))
																				{
																					VerifyTableAction val37 = _003C_003EO._003C18_003E__Verify;
																					if (val37 == null)
																					{
																						VerifyTableAction val38 = IAreaNameSystemPromptVerify.Verify;
																						_003C_003EO._003C18_003E__Verify = val38;
																						val37 = val38;
																					}
																					if (verifier.VerifyVectorOfTables(tablePos, (short)78, val37, false))
																					{
																						VerifyTableAction val39 = _003C_003EO._003C19_003E__Verify;
																						if (val39 == null)
																						{
																							VerifyTableAction val40 = ITrackCustomBoardOnBtLogicNodeVerify.Verify;
																							_003C_003EO._003C19_003E__Verify = val40;
																							val39 = val40;
																						}
																						if (verifier.VerifyTable(tablePos, (short)80, val39, false) && verifier.VerifyVectorOfData(tablePos, (short)82, 1uL, false) && verifier.VerifyField(tablePos, (short)86, 1uL, 1uL, false))
																						{
																							VerifyTableAction val41 = _003C_003EO._003C20_003E__Verify;
																							if (val41 == null)
																							{
																								VerifyTableAction val42 = IPerformanceSettingVerify.Verify;
																								_003C_003EO._003C20_003E__Verify = val42;
																								val41 = val42;
																							}
																							if (verifier.VerifyTable(tablePos, (short)88, val41, false) && verifier.VerifyField(tablePos, (short)90, 2uL, 2uL, false))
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
							}
						}
					}
				}
			}
		}
		return false;
	}
}
