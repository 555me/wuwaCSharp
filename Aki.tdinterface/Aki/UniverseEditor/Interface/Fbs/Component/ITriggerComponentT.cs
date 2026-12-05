using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITriggerComponentT
{
	public bool Disabled { get; set; }

	public IEntityMatchT Match { get; set; }

	public int MaxTriggerTimes { get; set; }

	public int MatchTypeCount { get; set; }

	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public ITriggerExitConfigT ExitConfig { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public bool ChangeRoleTrigger { get; set; }

	public bool ClientPrePerformance { get; set; }

	public bool OnlineDisableTip { get; set; }

	public bool OnlineAutoExit { get; set; }

	public byte NullMask { get; set; }

	public ITriggerComponentT()
	{
		Disabled = false;
		Match = null;
		MaxTriggerTimes = 0;
		MatchTypeCount = 0;
		Condition = null;
		Actions = null;
		ExitConfig = null;
		MatchRoleOption = null;
		ChangeRoleTrigger = false;
		ClientPrePerformance = false;
		OnlineDisableTip = false;
		OnlineAutoExit = false;
		NullMask = 0;
	}
}
