using System.Runtime.CompilerServices;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDisableModulePlayerOperationVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyUnionAction _003C0_003E__Verify;

		public static VerifyUnionAction _003C1_003E__Verify;

		public static VerifyUnionAction _003C2_003E__Verify;

		public static VerifyUnionAction _003C3_003E__Verify;

		public static VerifyUnionAction _003C4_003E__Verify;

		public static VerifyUnionAction _003C5_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false))
		{
			VerifyUnionAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyUnionAction val2 = TMoveOperationVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyUnion(tablePos, (short)6, (short)8, val, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TSkillOperationVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)10, (short)12, val3, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false))
				{
					VerifyUnionAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyUnionAction val6 = TCameraOperationVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyUnion(tablePos, (short)14, (short)16, val5, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false))
					{
						VerifyUnionAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyUnionAction val8 = TUiOperationVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyUnion(tablePos, (short)18, (short)20, val7, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false))
						{
							VerifyUnionAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyUnionAction val10 = TSceneInteractionOperationVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyUnion(tablePos, (short)22, (short)24, val9, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false))
							{
								VerifyUnionAction val11 = _003C_003EO._003C5_003E__Verify;
								if (val11 == null)
								{
									VerifyUnionAction val12 = TPlayerAiControlVerify.Verify;
									_003C_003EO._003C5_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyUnion(tablePos, (short)26, (short)28, val11, false))
								{
									return verifier.VerifyTableEnd(tablePos);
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
