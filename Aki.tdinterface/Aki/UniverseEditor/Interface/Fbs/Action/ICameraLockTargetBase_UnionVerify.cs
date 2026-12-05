using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICameraLockTargetBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICameraLockTargetBase_Union)typeId switch
		{
			ICameraLockTargetBase_Union.ICameraLockTargetBase => ICameraLockTargetBaseVerify.Verify(verifier, tablePos), 
			ICameraLockTargetBase_Union.ICameraLockTargetPosition => ICameraLockTargetPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
