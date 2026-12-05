using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITalkEffectStop_SetValue
{
	public ETalkEffectActionType Type;

	public List<string>? EffectKeys;

	public float? DelayTime;

	public bool? ImmediatelyDestroy;
}
