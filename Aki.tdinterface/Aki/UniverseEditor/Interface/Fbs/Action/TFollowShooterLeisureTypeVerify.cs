using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFollowShooterLeisureTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFollowShooterLeisureType)typeId switch
		{
			TFollowShooterLeisureType.IFollowShooterLeaveThrowInteractionPoint => IFollowShooterLeaveThrowInteractionPointVerify.Verify(verifier, tablePos), 
			TFollowShooterLeisureType.IFollowShooterResetToPlayer => IFollowShooterResetToPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
