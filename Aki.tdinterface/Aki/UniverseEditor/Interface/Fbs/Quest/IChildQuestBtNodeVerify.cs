using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IChildQuestBtNodeVerify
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
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected Obj, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected Obj, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)8, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IFixProcessorVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)10, val, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IItemGetUiConfigSpecialQuestVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)20, val3, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)24, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)30, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)32, 1uL, 1uL, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IActionInfoVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyVectorOfTables(tablePos, (short)34, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C2_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IActionInfoVerify.Verify;
							_003C_003EO._003C2_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyVectorOfTables(tablePos, (short)36, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C3_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = ITrackTargetVerify.Verify;
								_003C_003EO._003C3_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)38, val9, false) && verifier.VerifyField(tablePos, (short)40, 1uL, 1uL, false))
							{
								VerifyUnionAction val11 = _003C_003EO._003C4_003E__Verify;
								if (val11 == null)
								{
									VerifyUnionAction val12 = TChildQuestConditionVerify.Verify;
									_003C_003EO._003C4_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyUnion(tablePos, (short)40, (short)42, val11, false) && verifier.VerifyField(tablePos, (short)44, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)46, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)48, 1uL, 1uL, false))
								{
									VerifyUnionAction val13 = _003C_003EO._003C5_003E__Verify;
									if (val13 == null)
									{
										VerifyUnionAction val14 = TSaveConfigVerify.Verify;
										_003C_003EO._003C5_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyUnion(tablePos, (short)48, (short)50, val13, false) && verifier.VerifyField(tablePos, (short)52, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)54, 4uL, 4uL, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C6_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = IStuckCheckConditionVerify.Verify;
											_003C_003EO._003C6_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyVectorOfTables(tablePos, (short)56, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C7_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = ITrackAreaTextVerify.Verify;
												_003C_003EO._003C7_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)58, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C8_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = ITrackCustomBoardVerify.Verify;
													_003C_003EO._003C8_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyTable(tablePos, (short)60, val19, false) && verifier.VerifyField(tablePos, (short)62, 2uL, 2uL, false))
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
		return false;
	}
}
