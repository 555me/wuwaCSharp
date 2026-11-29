using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityStateComponentT
{
	public string Type { get; set; }

	public string State { get; set; }

	public bool Disabled { get; set; }

	public IConditionGroupT StateChangeCondition { get; set; }

	public List<IStateChangeBehaviorT> StateChangeBehaviors { get; set; }

	public bool InstantActionsOnStateChange { get; set; }

	public ILockConfigT LockConfig { get; set; }

	public List<IStateConfigT> StateConfigs { get; set; }

	public List<string> CycleStates { get; set; }

	public string PrefabPerformanceType { get; set; }

	public byte NullMask { get; set; }

	public IEntityStateComponentT()
	{
		Type = null;
		State = null;
		Disabled = false;
		StateChangeCondition = null;
		StateChangeBehaviors = null;
		InstantActionsOnStateChange = false;
		LockConfig = null;
		StateConfigs = null;
		CycleStates = null;
		PrefabPerformanceType = null;
		NullMask = 0;
	}
}
