namespace Aki.TDConfigMgr.Action;

public class IPlayRegisteredMontageRender_SetValue
{
	public int EntityId;

	public bool? IsOverlayMontage;

	public IMontageId MontageId;

	public int? FaceExpressionId;

	public float? LoopDuration;

	public int? RepeatTimes;

	public bool? KeepMontageWhenEnd;

	public bool? KeepMontageAfterFlow;
}
