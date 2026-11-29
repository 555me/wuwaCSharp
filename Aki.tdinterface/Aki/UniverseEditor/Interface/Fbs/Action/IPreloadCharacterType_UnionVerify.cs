using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPreloadCharacterType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPreloadCharacterType_Union)typeId switch
		{
			IPreloadCharacterType_Union.IPreloadCharacterType => IPreloadCharacterTypeVerify.Verify(verifier, tablePos), 
			IPreloadCharacterType_Union.IPreloadTrialCharacterForSkill => IPreloadTrialCharacterForSkillVerify.Verify(verifier, tablePos), 
			IPreloadCharacterType_Union.IPreloadPhantomCharacterForSkill => IPreloadPhantomCharacterForSkillVerify.Verify(verifier, tablePos), 
			IPreloadCharacterType_Union.IPreloadMp4s => IPreloadMp4sVerify.Verify(verifier, tablePos), 
			IPreloadCharacterType_Union.IPreloadFlows => IPreloadFlowsVerify.Verify(verifier, tablePos), 
			IPreloadCharacterType_Union.IPreloadLinkResource => IPreloadLinkResourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
