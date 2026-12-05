using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IBaseSplinePointTypeVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IVectorInfoVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)4, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C0_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IVectorInfoVerify.Verify;
					_003C_003EO._003C0_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyTable(tablePos, (short)6, val3, false))
				{
					VerifyTableAction val5 = _003C_003EO._003C0_003E__Verify;
					if (val5 == null)
					{
						VerifyTableAction val6 = IVectorInfoVerify.Verify;
						_003C_003EO._003C0_003E__Verify = val6;
						val5 = val6;
					}
					if (verifier.VerifyTable(tablePos, (short)8, val5, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
					{
						VerifyTableAction val7 = _003C_003EO._003C0_003E__Verify;
						if (val7 == null)
						{
							VerifyTableAction val8 = IVectorInfoVerify.Verify;
							_003C_003EO._003C0_003E__Verify = val8;
							val7 = val8;
						}
						if (verifier.VerifyTable(tablePos, (short)12, val7, false))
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
