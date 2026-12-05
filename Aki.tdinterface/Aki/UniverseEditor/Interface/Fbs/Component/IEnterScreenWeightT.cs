namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEnterScreenWeightT
{
	public EExploreSkillSearchTargetCfg Type { get; set; }

	public int Weight { get; set; }

	public IEnterScreenWeightT()
	{
		Type = EExploreSkillSearchTargetCfg.AngleWeight;
		Weight = 0;
	}
}
