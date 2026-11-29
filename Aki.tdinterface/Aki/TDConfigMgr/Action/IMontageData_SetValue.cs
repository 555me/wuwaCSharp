using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IMontageData_SetValue
{
	public int ActorIndex;

	public int? MontageId;

	public bool? IsAbpMontage;

	public bool? IsLoop;

	public bool? KeepPose;

	public float? DelayTime;

	public bool? EndLoopingMontage;

	public bool? EndMontageDirectly;

	public bool? StartFromLoop;

	public IMontageParam? OverlayMontage;

	public int? FaceExpressionId;

	public bool? KeepFaceExpression;

	public List<IActorFxEmotePlay>? FxEmote;
}
