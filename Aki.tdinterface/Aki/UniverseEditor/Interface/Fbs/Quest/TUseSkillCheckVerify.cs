using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TUseSkillCheckVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TUseSkillCheck)typeId switch
		{
			TUseSkillCheck.IUseSkillCheckByFollowShooterSkillId => IUseSkillCheckByFollowShooterSkillIdVerify.Verify(verifier, tablePos), 
			TUseSkillCheck.IUseSkillCheckBySkillGenre => IUseSkillCheckBySkillGenreVerify.Verify(verifier, tablePos), 
			TUseSkillCheck.IUseSkillCheckBySkillId => IUseSkillCheckBySkillIdVerify.Verify(verifier, tablePos), 
			TUseSkillCheck.IUseSkillCheckByVisionShowId => IUseSkillCheckByVisionShowIdVerify.Verify(verifier, tablePos), 
			TUseSkillCheck.IUseSkillCheckByVisionSummonId => IUseSkillCheckByVisionSummonIdVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
