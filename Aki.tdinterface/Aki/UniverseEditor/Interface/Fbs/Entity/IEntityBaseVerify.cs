using System.Runtime.CompilerServices;
using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class IEntityBaseVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyVectorOfStrings(tablePos, (short)6, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false) && verifier.VerifyVectorOfStrings(tablePos, (short)10, false) && verifier.VerifyString(tablePos, (short)12, false) && verifier.VerifyString(tablePos, (short)14, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = TComponentsDataVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)16, val, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false))
			{
				return verifier.VerifyTableEnd(tablePos);
			}
		}
		return false;
	}
}
