using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IUseSkillCheckBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUseSkillCheckBase_Union)typeId switch
		{
			IUseSkillCheckBase_Union.IUseSkillCheckBase => IUseSkillCheckBaseVerify.Verify(verifier, tablePos), 
			IUseSkillCheckBase_Union.IUseSkillCheckBySkillGenre => IUseSkillCheckBySkillGenreVerify.Verify(verifier, tablePos), 
			IUseSkillCheckBase_Union.IUseSkillCheckBySkillId => IUseSkillCheckBySkillIdVerify.Verify(verifier, tablePos), 
			IUseSkillCheckBase_Union.IUseSkillCheckByVisionSummonId => IUseSkillCheckByVisionSummonIdVerify.Verify(verifier, tablePos), 
			IUseSkillCheckBase_Union.IUseSkillCheckByVisionShowId => IUseSkillCheckByVisionShowIdVerify.Verify(verifier, tablePos), 
			IUseSkillCheckBase_Union.IUseSkillCheckByFollowShooterSkillId => IUseSkillCheckByFollowShooterSkillIdVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
