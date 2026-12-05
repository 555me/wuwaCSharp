using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientFollowShooterLeisureTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientFollowShooterLeisureType)typeId switch
		{
			TClientFollowShooterLeisureType.IClientFollowShooterPlayAnimation => IClientFollowShooterPlayAnimationVerify.Verify(verifier, tablePos), 
			TClientFollowShooterLeisureType.IClientFollowShooterPlaySkill => IClientFollowShooterPlaySkillVerify.Verify(verifier, tablePos), 
			TClientFollowShooterLeisureType.IClientFollowShooterResetToPlayer => IClientFollowShooterResetToPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
