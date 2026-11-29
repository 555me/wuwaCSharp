using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAdjustFixedCameraVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyUnionAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;

		public static VerifyTableAction _003C4_003E__Verify;

		public static VerifyTableAction _003C5_003E__Verify;

		public static VerifyUnionAction _003C6_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected Obj, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected Obj, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected Obj, but got Unknown
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected Obj, but got Unknown
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IBaseCurveVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)10, val, false) && verifier.VerifyField(tablePos, (short)12, 4uL, 4uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IBaseCurveVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)14, val3, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)20, 4uL, 4uL, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C1_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IVectorInfoVerify.Verify;
						_003C_003EO._003C1_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)22, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C1_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IVectorInfoVerify.Verify;
							_003C_003EO._003C1_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)24, val7, false) && verifier.VerifyField(tablePos, (short)26, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)28, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)30, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)32, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)34, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)38, 1uL, 1uL, false))
						{
							VerifyUnionAction val9 = _003C_003EO._003C2_003E__Verify;
							if (val9 == null)
							{
								VerifyUnionAction val10 = TGravityDirectionVerify.Verify;
								_003C_003EO._003C2_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyUnion(tablePos, (short)38, (short)40, val9, false) && verifier.VerifyField(tablePos, (short)42, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)44, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)46, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C1_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IVectorInfoVerify.Verify;
									_003C_003EO._003C1_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)48, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C1_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IVectorInfoVerify.Verify;
										_003C_003EO._003C1_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)50, val13, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C3_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = IBlendFunctionVerify.Verify;
											_003C_003EO._003C3_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyTable(tablePos, (short)52, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C3_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IBlendFunctionVerify.Verify;
												_003C_003EO._003C3_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)54, val17, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C4_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = IAdjustFixedCameraOrthogonalConfigVerify.Verify;
													_003C_003EO._003C4_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyTable(tablePos, (short)56, val19, false))
												{
													VerifyTableAction val21 = _003C_003EO._003C5_003E__Verify;
													if (val21 == null)
													{
														VerifyTableAction val22 = IAdjustFixedCameraRotateConfigVerify.Verify;
														_003C_003EO._003C5_003E__Verify = val22;
														val21 = val22;
													}
													if (verifier.VerifyTable(tablePos, (short)58, val21, false) && verifier.VerifyField(tablePos, (short)60, 1uL, 1uL, false))
													{
														VerifyUnionAction val23 = _003C_003EO._003C6_003E__Verify;
														if (val23 == null)
														{
															VerifyUnionAction val24 = TTargetEntityVerify.Verify;
															_003C_003EO._003C6_003E__Verify = val24;
															val23 = val24;
														}
														if (verifier.VerifyUnion(tablePos, (short)60, (short)62, val23, false) && verifier.VerifyField(tablePos, (short)64, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)66, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)68, 2uL, 2uL, false))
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
