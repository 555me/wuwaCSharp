using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISequenceInteractStage_SetValue
{
	public List<IInteractEffect>? EnterStageEffects;

	public List<IInteractPoint> InteractPoints;

	public string? UiTipText;

	public bool? IsResetAfterStageEnd;
}
