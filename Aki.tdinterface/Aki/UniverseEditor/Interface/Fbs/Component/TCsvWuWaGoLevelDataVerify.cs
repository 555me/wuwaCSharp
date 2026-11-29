using System.Runtime.CompilerServices;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TCsvWuWaGoLevelDataVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;

		public static VerifyTableAction _003C1_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IWuWaGoGridDataVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyVectorOfTables(tablePos, (short)6, val, false))
			{
				VerifyTableAction val3 = _003C_003EO._003C1_003E__Verify;
				if (val3 == null)
				{
					VerifyTableAction val4 = IWuWaGoRoleInfoVerify.Verify;
					_003C_003EO._003C1_003E__Verify = val4;
					val3 = val4;
				}
				if (verifier.VerifyVectorOfTables(tablePos, (short)8, val3, false))
				{
					return verifier.VerifyTableEnd(tablePos);
				}
			}
		}
		return false;
	}
}
