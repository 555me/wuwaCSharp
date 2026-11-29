using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAngleWeightT
{
	public EExploreSkillSearchTargetCfg Type { get; set; }

	public List<IEntityAngleWeightT> AngleWeight { get; set; }

	public IAngleWeightT()
	{
		Type = EExploreSkillSearchTargetCfg.AngleWeight;
		AngleWeight = null;
	}
}
