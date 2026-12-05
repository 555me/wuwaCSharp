using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TExploreSkillSearchTargetCfgVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TExploreSkillSearchTargetCfg)typeId switch
		{
			TExploreSkillSearchTargetCfg.IAngleWeight => IAngleWeightVerify.Verify(verifier, tablePos), 
			TExploreSkillSearchTargetCfg.IEnterScreenWeight => IEnterScreenWeightVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
