namespace Aki.TDConfigMgr.Action;

public class ITalkEffectPlay_SetValue
{
	public ETalkEffectActionType Type;

	public ITalkCommonEffect Effect;

	public bool? KeepPlay;

	public string? EffectKey;

	public float? DelayTime;
}
