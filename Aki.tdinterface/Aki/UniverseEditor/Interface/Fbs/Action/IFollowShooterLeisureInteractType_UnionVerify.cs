using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFollowShooterLeisureInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFollowShooterLeisureInteractType_Union)typeId switch
		{
			IFollowShooterLeisureInteractType_Union.IFollowShooterLeisureInteractType => IFollowShooterLeisureInteractTypeVerify.Verify(verifier, tablePos), 
			IFollowShooterLeisureInteractType_Union.IFollowShooterResetToPlayer => IFollowShooterResetToPlayerVerify.Verify(verifier, tablePos), 
			IFollowShooterLeisureInteractType_Union.IFollowShooterLeaveThrowInteractionPoint => IFollowShooterLeaveThrowInteractionPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
