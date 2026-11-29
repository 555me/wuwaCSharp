using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBeamReceiveComponentT
{
	public bool Disabled { get; set; }

	public string ReceiveTarget { get; set; }

	public float Duration { get; set; }

	public IConditionGroupT ReceiveCondition { get; set; }

	public List<IActionInfoT> BeginActions { get; set; }

	public List<IActionInfoT> CompleteActions { get; set; }

	public List<IActionInfoT> StopActions { get; set; }

	public byte NullMask { get; set; }

	public IBeamReceiveComponentT()
	{
		Disabled = false;
		ReceiveTarget = null;
		Duration = 0f;
		ReceiveCondition = null;
		BeginActions = null;
		CompleteActions = null;
		StopActions = null;
		NullMask = 0;
	}
}
