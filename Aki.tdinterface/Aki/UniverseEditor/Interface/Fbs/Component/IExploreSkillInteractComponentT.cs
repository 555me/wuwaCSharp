using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillInteractComponentT
{
	public bool Disabled { get; set; }

	public string ExploreSkillUiResource { get; set; }

	public TExploreSkillInteractOptionUnion Option { get; set; }

	public int PlayerStateRestritionId { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public IConditionGroupT Condition { get; set; }

	public TExploreSkillSearchTargetCfgUnion SearchTargetCfg { get; set; }

	public IIgnoresCollisionCfgT IgnoresCollisionCfg { get; set; }

	public List<string> SelfInteractBlockDetectionKeys { get; set; }

	public byte NullMask { get; set; }

	public IExploreSkillInteractComponentT()
	{
		Disabled = false;
		ExploreSkillUiResource = null;
		Option = null;
		PlayerStateRestritionId = 0;
		MatchRoleOption = null;
		Condition = null;
		SearchTargetCfg = null;
		IgnoresCollisionCfg = null;
		SelfInteractBlockDetectionKeys = null;
		NullMask = 0;
	}
}
