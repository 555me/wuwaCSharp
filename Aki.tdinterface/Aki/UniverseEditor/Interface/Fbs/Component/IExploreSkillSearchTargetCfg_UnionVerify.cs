using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IExploreSkillSearchTargetCfg_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExploreSkillSearchTargetCfg_Union)typeId switch
		{
			IExploreSkillSearchTargetCfg_Union.IExploreSkillSearchTargetCfg => IExploreSkillSearchTargetCfgVerify.Verify(verifier, tablePos), 
			IExploreSkillSearchTargetCfg_Union.IAngleWeight => IAngleWeightVerify.Verify(verifier, tablePos), 
			IExploreSkillSearchTargetCfg_Union.IEnterScreenWeight => IEnterScreenWeightVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
