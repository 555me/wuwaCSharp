using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookFetchComponentT
{
	public bool Disabled { get; set; }

	public ISphereTriggerShapeT Range { get; set; }

	public bool UseRangeComponent { get; set; }

	public IHookFetchMoveUniformT MoveMode { get; set; }

	public IConditionGroupT HookEnableCondition { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public byte NullMask { get; set; }

	public IHookFetchComponentT()
	{
		Disabled = false;
		Range = null;
		UseRangeComponent = false;
		MoveMode = null;
		HookEnableCondition = null;
		HookActions = null;
		FinishActions = null;
		NullMask = 0;
	}
}
