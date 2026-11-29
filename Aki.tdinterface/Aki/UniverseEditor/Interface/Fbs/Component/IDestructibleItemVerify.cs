using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IDestructibleItemVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyUnionAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;

		public static VerifyTableAction _003C4_003E__Verify;

		public static VerifyTableAction _003C5_003E__Verify;

		public static VerifyTableAction _003C6_003E__Verify;

		public static VerifyTableAction _003C7_003E__Verify;

		public static VerifyTableAction _003C8_003E__Verify;

		public static VerifyTableAction _003C9_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false))
		{
			VerifyUnionAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyUnionAction val2 = THitBulletTypeVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyUnion(tablePos, (short)6, (short)8, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IHitTimeScaleRatioVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)10, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C1_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IHitTimeScaleRatioVerify.Verify;
						_003C_003EO._003C1_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)12, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C2_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IAimPartVerify.Verify;
							_003C_003EO._003C2_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyVectorOfTables(tablePos, (short)14, val7, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C3_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IDurabilityWornVerify.Verify;
								_003C_003EO._003C3_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)20, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C4_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IDurabilityStateConfigVerify.Verify;
									_003C_003EO._003C4_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)22, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C5_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IVectorInfoVerify.Verify;
										_003C_003EO._003C5_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)24, val13, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C6_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = IActionInfoVerify.Verify;
											_003C_003EO._003C6_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyVectorOfTables(tablePos, (short)26, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C7_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = ISkillDamageVerify.Verify;
												_003C_003EO._003C7_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)28, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C8_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = IElementDamageVerify.Verify;
													_003C_003EO._003C8_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyTable(tablePos, (short)30, val19, false))
												{
													VerifyTableAction val21 = _003C_003EO._003C9_003E__Verify;
													if (val21 == null)
													{
														VerifyTableAction val22 = IWeaponDamageVerify.Verify;
														_003C_003EO._003C9_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyTable(tablePos, (short)32, val21, false) && verifier.VerifyVectorOfData(tablePos, (short)34, 1uL, false) && verifier.VerifyField(tablePos, (short)38, 1uL, 1uL, false))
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
		return false;
	}
}
