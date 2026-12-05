using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IHookLockPointVerify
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
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected Obj, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected Obj, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = ISphereTriggerShapeVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)6, val, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)10, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = ICameraGazeVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)18, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IGazeNextPointAfterInteractVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)20, val5, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)24, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)28, 4uL, 4uL, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IConditionGroupVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)30, val7, false) && verifier.VerifyField(tablePos, (short)32, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)34, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)38, 1uL, 1uL, false))
						{
							VerifyUnionAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyUnionAction val10 = THookLockScreenDetectTypeVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyUnion(tablePos, (short)38, (short)40, val9, false) && verifier.VerifyField(tablePos, (short)42, 1uL, 1uL, false))
							{
								VerifyUnionAction val11 = _003C_003EO._003C5_003E__Verify;
								if (val11 == null)
								{
									VerifyUnionAction val12 = THookInteractConfigVerify.Verify;
									_003C_003EO._003C5_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyUnion(tablePos, (short)42, (short)44, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C6_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IMechHookInteractConfigVerify.Verify;
										_003C_003EO._003C6_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)46, val13, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C7_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = IMotorHookConfigVerify.Verify;
											_003C_003EO._003C7_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyTable(tablePos, (short)48, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C8_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IHookGravityConfigVerify.Verify;
												_003C_003EO._003C8_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)50, val17, false) && verifier.VerifyField(tablePos, (short)52, 1uL, 1uL, false))
											{
												VerifyTableAction val19 = _003C_003EO._003C9_003E__Verify;
												if (val19 == null)
												{
													VerifyTableAction val20 = IHookPerformanceConfigVerify.Verify;
													_003C_003EO._003C9_003E__Verify = val20;
													val19 = val20;
												}
												if (verifier.VerifyTable(tablePos, (short)54, val19, false) && verifier.VerifyField(tablePos, (short)56, 2uL, 2uL, false))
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
