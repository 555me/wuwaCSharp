using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILongPressInteractConfig_SetValue
{
	public float PressDuration;

	public ILongPressEffectConfig? PressEffect;

	public ILongPressInteractStyleConfig? Style;

	public bool? ResetFromCurrentProgress;

	public ILongPressButtonActionMapping? LongPressButtonActionMapping;

	public List<ActionInfo>? LongPressStartActions;

	public List<ActionInfo>? LongPressInterruptedActions;

	public List<ActionInfo>? LongPressSuccessActions;

	public List<ILongPressProgressAction>? LongPressProgressActions;
}
