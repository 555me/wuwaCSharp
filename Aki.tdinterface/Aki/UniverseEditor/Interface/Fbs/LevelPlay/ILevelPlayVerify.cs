using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class ILevelPlayVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;

		public static VerifyUnionAction _003C4_003E__Verify;

		public static VerifyUnionAction _003C5_003E__Verify;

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
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected Obj, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected Obj, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected Obj, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected Obj, but got Unknown
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected Obj, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Expected Obj, but got Unknown
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Expected Obj, but got Unknown
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Expected Obj, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Expected Obj, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected Obj, but got Unknown
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Expected Obj, but got Unknown
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Expected Obj, but got Unknown
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Expected Obj, but got Unknown
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyVectorOfStrings(tablePos, (short)6, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false) && verifier.VerifyVectorOfStrings(tablePos, (short)10, false) && verifier.VerifyField(tablePos, (short)12, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)14, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)20, 4uL, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)22, 1uL, false) && verifier.VerifyString(tablePos, (short)24, false) && verifier.VerifyField(tablePos, (short)26, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)28, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)30, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)32, 1uL, 1uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)34, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)38, false) && verifier.VerifyField(tablePos, (short)40, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)42, 4uL, 4uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = ILevelPlayZaxisVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)44, val, false) && verifier.VerifyField(tablePos, (short)46, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)48, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)50, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)52, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)54, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)56, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)58, 1uL, 1uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IActionInfoVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyVectorOfTables(tablePos, (short)60, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C1_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IActionInfoVerify.Verify;
						_003C_003EO._003C1_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyVectorOfTables(tablePos, (short)62, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C2_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = ILevelPlayMarkVerify.Verify;
							_003C_003EO._003C2_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)64, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C3_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = ILevelPlayTrackVerify.Verify;
								_003C_003EO._003C3_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)66, val9, false) && verifier.VerifyField(tablePos, (short)68, 1uL, 1uL, false))
							{
								VerifyUnionAction val11 = _003C_003EO._003C4_003E__Verify;
								if (val11 == null)
								{
									VerifyUnionAction val12 = TLevelPlayRewardVerify.Verify;
									_003C_003EO._003C4_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyUnion(tablePos, (short)68, (short)70, val11, false) && verifier.VerifyField(tablePos, (short)72, 1uL, 1uL, false))
								{
									VerifyUnionAction val13 = _003C_003EO._003C5_003E__Verify;
									if (val13 == null)
									{
										VerifyUnionAction val14 = TLevelPlayRefreshVerify.Verify;
										_003C_003EO._003C5_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyUnion(tablePos, (short)72, (short)74, val13, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C6_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = ILevelPlayOpenConditionVerify.Verify;
											_003C_003EO._003C6_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyTable(tablePos, (short)76, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C7_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = ILevelPlayActiveVerify.Verify;
												_003C_003EO._003C7_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)78, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C1_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = IActionInfoVerify.Verify;
													_003C_003EO._003C1_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyVectorOfTables(tablePos, (short)80, val19, false))
												{
													VerifyTableAction val21 = _003C_003EO._003C1_003E__Verify;
													if (val21 == null)
													{
														VerifyTableAction val22 = IActionInfoVerify.Verify;
														_003C_003EO._003C1_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyVectorOfTables(tablePos, (short)82, val21, false) && verifier.VerifyField(tablePos, (short)84, 4uL, 4uL, false))
													{
														VerifyTableAction val23 = _003C_003EO._003C8_003E__Verify;
														if (val23 == null)
														{
															VerifyTableAction val24 = ILevelPlayExploratoryConfigVerify.Verify;
															_003C_003EO._003C8_003E__Verify = val24;
															val23 = val24;
														}
														if (verifier.VerifyTable(tablePos, (short)86, val23, false) && verifier.VerifyVectorOfData(tablePos, (short)88, 4uL, false))
														{
															VerifyTableAction val25 = _003C_003EO._003C9_003E__Verify;
															if (val25 == null)
															{
																VerifyTableAction val26 = IBehaviorTreeVerify.Verify;
																_003C_003EO._003C9_003E__Verify = val26;
																val25 = val26;
															}
															if (verifier.VerifyTable(tablePos, (short)90, val25, false))
															{
																VerifyTableAction val27 = _003C_003EO._003C10_003E__Verify;
																if (val27 == null)
																{
																	VerifyTableAction val28 = ILevelPlayFixProcessorVerify.Verify;
																	_003C_003EO._003C10_003E__Verify = val28;
																	val27 = val28;
																}
																if (verifier.VerifyTable(tablePos, (short)92, val27, false) && verifier.VerifyField(tablePos, (short)94, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)96, 4uL, 4uL, false))
																{
																	VerifyTableAction val29 = _003C_003EO._003C11_003E__Verify;
																	if (val29 == null)
																	{
																		VerifyTableAction val30 = IRangeAbsorbPhantomVerify.Verify;
																		_003C_003EO._003C11_003E__Verify = val30;
																		val29 = val30;
																	}
																	if (verifier.VerifyTable(tablePos, (short)98, val29, false))
																	{
																		VerifyTableAction val31 = _003C_003EO._003C12_003E__Verify;
																		if (val31 == null)
																		{
																			VerifyTableAction val32 = IRewardConfigVerify.Verify;
																			_003C_003EO._003C12_003E__Verify = val32;
																			val31 = val32;
																		}
																		if (verifier.VerifyTable(tablePos, (short)100, val31, false) && verifier.VerifyField(tablePos, (short)102, 1uL, 1uL, false))
																		{
																			VerifyTableAction val33 = _003C_003EO._003C13_003E__Verify;
																			if (val33 == null)
																			{
																				VerifyTableAction val34 = ILevelPlayRecallConfigVerify.Verify;
																				_003C_003EO._003C13_003E__Verify = val34;
																				val33 = val34;
																			}
																			if (verifier.VerifyTable(tablePos, (short)104, val33, false))
																			{
																				VerifyTableAction val35 = _003C_003EO._003C14_003E__Verify;
																				if (val35 == null)
																				{
																					VerifyTableAction val36 = IEntityRefSearchPropVerify.Verify;
																					_003C_003EO._003C14_003E__Verify = val36;
																					val35 = val36;
																				}
																				if (verifier.VerifyTable(tablePos, (short)106, val35, false) && verifier.VerifyVectorOfStrings(tablePos, (short)108, false) && verifier.VerifyString(tablePos, (short)110, false) && verifier.VerifyField(tablePos, (short)112, 4uL, 4uL, false))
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
		return false;
	}
}
