using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientFollowShooterLeisureInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientFollowShooterLeisureInteractType_Union)typeId switch
		{
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterLeisureInteractType => IClientFollowShooterLeisureInteractTypeVerify.Verify(verifier, tablePos), 
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterResetToPlayer => IClientFollowShooterResetToPlayerVerify.Verify(verifier, tablePos), 
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterPlayAnimation => IClientFollowShooterPlayAnimationVerify.Verify(verifier, tablePos), 
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterPlaySkill => IClientFollowShooterPlaySkillVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
