using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IFinishRollBlockVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyUnionAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IConditionGroupVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)6, val, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)10, 4uL, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)12, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)14, 1uL, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)20, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TVarRefVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)22, (short)24, val3, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false))
				{
					VerifyUnionAction val5 = _003C_003EO._003C1_003E__Verify;
					if (val5 == null)
					{
						VerifyUnionAction val6 = TVarRefVerify.Verify;
						_003C_003EO._003C1_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyUnion(tablePos, (short)26, (short)28, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C2_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IActionInfoVerify.Verify;
							_003C_003EO._003C2_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyVectorOfTables(tablePos, (short)30, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C2_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IActionInfoVerify.Verify;
								_003C_003EO._003C2_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyVectorOfTables(tablePos, (short)32, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C2_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IActionInfoVerify.Verify;
									_003C_003EO._003C2_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyVectorOfTables(tablePos, (short)34, val11, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false))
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
