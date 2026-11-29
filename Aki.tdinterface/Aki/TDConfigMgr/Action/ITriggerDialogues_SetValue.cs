using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITriggerDialogues_SetValue
{
	public EInteractEffectType Type;

	public float? DelayTime;

	public List<string> Talks;

	public IFocusObject? FocusObject;
}
