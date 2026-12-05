using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFoxJumpPositionOnPathDrivenSpawnedActorVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IVectorInfoVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)6, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IVectorInfoVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)8, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C1_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IFoxJumpShapeAndPointsParamsVerify.Verify;
						_003C_003EO._003C1_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)10, val5, false) && verifier.VerifyField(tablePos, (short)12, 4uL, 4uL, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C1_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IFoxJumpShapeAndPointsParamsVerify.Verify;
							_003C_003EO._003C1_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)14, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C2_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IBoxTriggerShapeVerify.Verify;
								_003C_003EO._003C2_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyTable(tablePos, (short)16, val9, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false))
							{
								return verifier.VerifyTableEnd(tablePos);
							}
						}
					}
				}
			}
		}
		return false;
	}
}
