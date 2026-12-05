using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISceneActorRefComponentVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;

		public static VerifyTableAction _003C2_003E__Verify;

		public static VerifyTableAction _003C3_003E__Verify;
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
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = ISceneActorRefGroupVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyVectorOfTables(tablePos, (short)6, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IActorRefVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyVectorOfTables(tablePos, (short)8, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C2_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = ILiftFloorSeqMarkConfigVerify.Verify;
						_003C_003EO._003C2_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)10, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C1_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IActorRefVerify.Verify;
							_003C_003EO._003C1_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyVectorOfTables(tablePos, (short)12, val7, false))
						{
							VerifyTableAction val9 = _003C_003EO._003C3_003E__Verify;
							if (val9 == null)
							{
								VerifyTableAction val10 = IRefactorActorRef2EntitiesVerify.Verify;
								_003C_003EO._003C3_003E__Verify = val10;
								val9 = val10;
							}
							if (verifier.VerifyVectorOfTables(tablePos, (short)14, val9, false))
							{
								VerifyTableAction val11 = _003C_003EO._003C1_003E__Verify;
								if (val11 == null)
								{
									VerifyTableAction val12 = IActorRefVerify.Verify;
									_003C_003EO._003C1_003E__Verify = val12;
									val11 = val12;
								}
								if (verifier.VerifyVectorOfTables(tablePos, (short)16, val11, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false))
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
