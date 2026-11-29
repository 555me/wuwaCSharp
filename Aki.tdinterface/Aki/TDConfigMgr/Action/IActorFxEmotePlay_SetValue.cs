namespace Aki.TDConfigMgr.Action;

public class IActorFxEmotePlay_SetValue
{
	public EActorFxEmoteType Type;

	public long FxEmoteId;

	public IActorFxEmoteOverrideConfig? OverrideConfig;

	public float? DelayTime;

	public bool? LoopPlay;

	public bool? KeepPlay;
}
