using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class IEditorConfigVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;

		public static VerifyTableAction _003C4_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected Obj, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IFlowStateIndexVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)10, val, false) && verifier.VerifyString(tablePos, (short)12, false) && verifier.VerifyVectorOfData(tablePos, (short)14, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)16, 4uL, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)20, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)24, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)30, 1uL, 1uL, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = ILaunchSettingShowInMainEditorVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)32, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IEditorStartConfigVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)34, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C3_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IEditorIndentationDisplaySettingVerify.Verify;
							_003C_003EO._003C3_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)36, val7, false) && verifier.VerifyField(tablePos, (short)38, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)40, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)42, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)44, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)46, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)48, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)50, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)52, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)54, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)56, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)58, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)60, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)62, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)64, 1uL, 1uL, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C4_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = Record_String_BooleanVerify.Verify;
								_003C_003EO._003C4_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyVectorOfTables(tablePos, (short)66, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C4_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = Record_String_BooleanVerify.Verify;
									_003C_003EO._003C4_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyVectorOfTables(tablePos, (short)68, val11, false) && verifier.VerifyField(tablePos, (short)70, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)72, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)74, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)76, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)78, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)80, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)82, false) && verifier.VerifyString(tablePos, (short)84, false))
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
