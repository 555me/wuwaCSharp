using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public static class IPhysicsAngularLimitVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyUnionAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false))
		{
			VerifyUnionAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyUnionAction val2 = TAngularConstraintMotionVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyUnion(tablePos, (short)4, (short)6, val, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false))
			{
				VerifyUnionAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyUnionAction val4 = TAngularConstraintMotionVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyUnion(tablePos, (short)8, (short)10, val3, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false))
				{
					VerifyUnionAction val5 = _003C_003EO._003C0_003E__Verify;
					if (val5 == null)
					{
						VerifyUnionAction val6 = TAngularConstraintMotionVerify.Verify;
						_003C_003EO._003C0_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyUnion(tablePos, (short)12, (short)14, val5, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C1_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IVectorInfoVerify.Verify;
							_003C_003EO._003C1_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)16, val7, false))
						{
							return verifier.VerifyTableEnd(tablePos);
						}
					}
				}
			}
		}
		return false;
	}
}
