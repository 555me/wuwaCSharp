using System.Runtime.CompilerServices;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class IVersionControlSaveConfig_CommitTasksVerify
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static VerifyTableAction _003C0_003E__Verify;
	}

	public static bool Verify(Verifier verifier, uint tablePos)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false))
		{
			VerifyTableAction val = _003C_003EO._003C0_003E__Verify;
			if (val == null)
			{
				VerifyTableAction val2 = IVersionControlSaveConfig_CommitTasks_SwarmRequestStatusVerify.Verify;
				_003C_003EO._003C0_003E__Verify = val2;
				val = val2;
			}
			if (verifier.VerifyTable(tablePos, (short)8, val, false) && verifier.VerifyVectorOfStrings(tablePos, (short)10, false) && verifier.VerifyVectorOfStrings(tablePos, (short)12, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)16, false) && verifier.VerifyField(tablePos, (short)18, 8uL, 8uL, false))
			{
				return verifier.VerifyTableEnd(tablePos);
			}
		}
		return false;
	}
}
