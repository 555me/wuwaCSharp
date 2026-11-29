namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillSearchTargetCfgT
{
	public EExploreSkillSearchTargetCfg Type { get; set; }

	public IExploreSkillSearchTargetCfgT()
	{
		Type = EExploreSkillSearchTargetCfg.AngleWeight;
	}
}
