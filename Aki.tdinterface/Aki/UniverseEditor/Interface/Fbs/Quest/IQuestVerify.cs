using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IQuestVerify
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
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected Obj, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected Obj, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Expected Obj, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected Obj, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected Obj, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected Obj, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected Obj, but got Unknown
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected Obj, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected Obj, but got Unknown
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Expected Obj, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected Obj, but got Unknown
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Expected Obj, but got Unknown
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected Obj, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected Obj, but got Unknown
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyVectorOfStrings(tablePos, (short)6, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false) && verifier.VerifyVectorOfStrings(tablePos, (short)10, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)20, 1uL, false) && verifier.VerifyString(tablePos, (short)22, false) && verifier.VerifyString(tablePos, (short)24, false) && verifier.VerifyString(tablePos, (short)26, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)30, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)32, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)34, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)38, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)40, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)42, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)44, false) && verifier.VerifyField(tablePos, (short)46, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IDistributeParamsVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)48, val, false) && verifier.VerifyField(tablePos, (short)50, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)52, 1uL, 1uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IAccessQuestConditionVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)54, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C1_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IAccessQuestConditionVerify.Verify;
						_003C_003EO._003C1_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)56, val5, false) && verifier.VerifyVectorOfData(tablePos, (short)58, 4uL, false) && verifier.VerifyField(tablePos, (short)60, 4uL, 4uL, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C2_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IQuestUnlockDelayTimeVerify.Verify;
							_003C_003EO._003C2_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)62, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C3_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IPreShowInfoVerify.Verify;
								_003C_003EO._003C3_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)64, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C4_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IAddInteractOptionVerify.Verify;
									_003C_003EO._003C4_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)66, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C5_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IActionInfoVerify.Verify;
										_003C_003EO._003C5_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyVectorOfTables(tablePos, (short)68, val13, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C5_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = IActionInfoVerify.Verify;
											_003C_003EO._003C5_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyVectorOfTables(tablePos, (short)70, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C5_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IActionInfoVerify.Verify;
												_003C_003EO._003C5_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyVectorOfTables(tablePos, (short)72, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C5_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = IActionInfoVerify.Verify;
													_003C_003EO._003C5_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyVectorOfTables(tablePos, (short)74, val19, false))
												{
													VerifyTableAction val21 = _003C_003EO._003C5_003E__Verify;
													if (val21 == null)
													{
														VerifyTableAction val22 = IActionInfoVerify.Verify;
														_003C_003EO._003C5_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyVectorOfTables(tablePos, (short)76, val21, false) && verifier.VerifyVectorOfData(tablePos, (short)78, 4uL, false) && verifier.VerifyField(tablePos, (short)80, 4uL, 4uL, false))
													{
														VerifyTableAction val23 = _003C_003EO._003C6_003E__Verify;
														if (val23 == null)
														{
															VerifyTableAction val24 = IFocusModeSettingVerify.Verify;
															_003C_003EO._003C6_003E__Verify = val24;
															val23 = val24;
														}
														if (verifier.VerifyTable(tablePos, (short)82, val23, false))
														{
															VerifyTableAction val25 = _003C_003EO._003C7_003E__Verify;
															if (val25 == null)
															{
																VerifyTableAction val26 = IHardBattleModeSettingVerify.Verify;
																_003C_003EO._003C7_003E__Verify = val26;
																val25 = val26;
															}
															if (verifier.VerifyTable(tablePos, (short)84, val25, false) && verifier.VerifyField(tablePos, (short)86, 1uL, 1uL, false))
															{
																VerifyTableAction val27 = _003C_003EO._003C8_003E__Verify;
																if (val27 == null)
																{
																	VerifyTableAction val28 = IBehaviorTreeVerify.Verify;
																	_003C_003EO._003C8_003E__Verify = val28;
																	val27 = val28;
																}
																if (verifier.VerifyTable(tablePos, (short)88, val27, false))
																{
																	VerifyTableAction val29 = _003C_003EO._003C9_003E__Verify;
																	if (val29 == null)
																	{
																		VerifyTableAction val30 = IQuestRecallConfigVerify.Verify;
																		_003C_003EO._003C9_003E__Verify = val30;
																		val29 = val30;
																	}
																	if (verifier.VerifyTable(tablePos, (short)90, val29, false))
																	{
																		VerifyTableAction val31 = _003C_003EO._003C10_003E__Verify;
																		if (val31 == null)
																		{
																			VerifyTableAction val32 = IEntityRefSearchPropVerify.Verify;
																			_003C_003EO._003C10_003E__Verify = val32;
																			val31 = val32;
																		}
																		if (verifier.VerifyTable(tablePos, (short)92, val31, false) && verifier.VerifyVectorOfStrings(tablePos, (short)94, false) && verifier.VerifyString(tablePos, (short)96, false) && verifier.VerifyField(tablePos, (short)98, 4uL, 4uL, false))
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
		return false;
	}
}
