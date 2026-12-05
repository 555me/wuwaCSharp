using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IMontageDataRender_SetValue
{
	public int ActorIndex;

	public IMontageParam? BaseMontage;

	public bool? EndLoopingMontage;

	public bool? EndMontageDirectly;

	public bool? StartFromLoop;

	public IMontageParam? OverlayMontage;

	public int? FaceExpressionId;

	public bool? KeepFaceExpression;

	public float? DelayTime;

	public List<IActorFxEmotePlay>? FxEmote;
}
