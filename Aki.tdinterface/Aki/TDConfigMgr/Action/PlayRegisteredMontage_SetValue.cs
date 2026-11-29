namespace Aki.TDConfigMgr.Action;

public class PlayRegisteredMontage_SetValue
{
	public int EntityId;

	public int MontageId;

	public bool? IsOverlayMontage;

	public bool? IsAbpMontage;

	public int? FaceExpressionId;

	public float? LoopDuration;

	public int? RepeatTimes;

	public bool? KeepMontageWhenEnd;

	public bool? KeepMontageAfterFlow;
}
