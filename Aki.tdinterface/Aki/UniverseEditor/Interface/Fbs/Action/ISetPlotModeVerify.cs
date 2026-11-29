using System.Runtime.CompilerServices;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetPlotModeVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyUnionAction _003C1_003E__Verify;

		public static VerifyUnionAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;

		public static VerifyTableAction _003C4_003E__Verify;

		public static VerifyTableAction _003C5_003E__Verify;

		public static VerifyTableAction _003C6_003E__Verify;

		public static VerifyTableAction _003C7_003E__Verify;

		public static VerifyTableAction _003C8_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected Obj, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected Obj, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IFadeInScreenVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)20, val, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)24, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TPromptStyleVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)24, (short)26, val3, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false))
				{
					VerifyUnionAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyUnionAction val6 = TSubtitleStyleVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyUnion(tablePos, (short)28, (short)30, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IPhoneMessageConfigVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)32, val7, false) && verifier.VerifyField(tablePos, (short)34, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IPlotFilmModeConfigVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)38, val9, false) && verifier.VerifyField(tablePos, (short)40, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)42, 1uL, 1uL, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C5_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IEntityControlConfigVerify.Verify;
									_003C_003EO._003C5_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyTable(tablePos, (short)44, val11, false))
								{
									VerifyTableAction val13 = _003C_003EO._003C6_003E__Verify;
									if (val13 == null)
									{
										VerifyTableAction val14 = IVisualNovelConfigVerify.Verify;
										_003C_003EO._003C6_003E__Verify = val14;
										val13 = val14;
									}
									if (verifier.VerifyTable(tablePos, (short)46, val13, false))
									{
										VerifyTableAction val15 = _003C_003EO._003C7_003E__Verify;
										if (val15 == null)
										{
											VerifyTableAction val16 = IPlotModeUiStyleLevelDVerify.Verify;
											_003C_003EO._003C7_003E__Verify = val16;
											val15 = val16;
										}
										if (verifier.VerifyTable(tablePos, (short)48, val15, false))
										{
											VerifyTableAction val17 = _003C_003EO._003C8_003E__Verify;
											if (val17 == null)
											{
												VerifyTableAction val18 = IPlotAudioConfigVerify.Verify;
												_003C_003EO._003C8_003E__Verify = val18;
												val17 = val18;
											}
											if (verifier.VerifyTable(tablePos, (short)50, val17, false) && verifier.VerifyField(tablePos, (short)52, 2uL, 2uL, false))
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
		return false;
	}
}
