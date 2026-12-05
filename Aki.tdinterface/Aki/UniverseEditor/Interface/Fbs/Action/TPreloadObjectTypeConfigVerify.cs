using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPreloadObjectTypeConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPreloadObjectTypeConfig)typeId switch
		{
			TPreloadObjectTypeConfig.IPreloadFlows => IPreloadFlowsVerify.Verify(verifier, tablePos), 
			TPreloadObjectTypeConfig.IPreloadLinkResource => IPreloadLinkResourceVerify.Verify(verifier, tablePos), 
			TPreloadObjectTypeConfig.IPreloadMp4s => IPreloadMp4sVerify.Verify(verifier, tablePos), 
			TPreloadObjectTypeConfig.IPreloadPhantomCharacterForSkill => IPreloadPhantomCharacterForSkillVerify.Verify(verifier, tablePos), 
			TPreloadObjectTypeConfig.IPreloadTrialCharacterForSkill => IPreloadTrialCharacterForSkillVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
