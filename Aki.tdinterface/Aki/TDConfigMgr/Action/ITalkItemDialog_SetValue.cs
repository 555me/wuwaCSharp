using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemDialog_SetValue
{
	public ETalkItemType? Type;

	public int Id;

	public int? PlotLineId;

	public string? PlotLineKey;

	public string Name;

	public bool? _folded;

	public EEditFlag? _editFlag;

	public int? WhoId;

	public int? TextId;

	public string? TidTalk;

	public float? WaitTime;

	public ICaptionParam? CaptionParams;

	public List<ActionInfo>? Actions;

	public List<ITalkOption>? Options;

	public ITalkOptionHintText? OptionHintText;

	public PlayMontage? Montage;

	public ICameraData? CameraData;

	public SetFlowTemplate? FlowTemplate;

	public List<SetFlowTemplate>? FlowTemplateList;

	public List<IMontageData>? ActorMontageArray;

	public List<IActorFaceExpression>? ActorFaceExpressionArray;

	public List<IActorLookAt>? ActorLookAtArray;

	public List<IActorTurnTo>? ActorTurnToArray;

	public IPostAkEventType? TalkAkEvent;

	public IPostAkEventType? TalkEndAkEvent;

	public IUniversalTone? UniversalTone;

	public ITalkBackground? BackgroundConfig;

	public bool? PlayVoice;

	public ITimeLimitOptionGroup? TimeLimitOptionGroup;

	public IGamepadShakeInTalk? GamepadShake;

	public List<ActionInfo>? IntroActions;

	public List<IActorFxEmote>? ActorFxEmoteArray;

	public List<ITalkEffectActionType>? TalkEffectArray;

	public List<IActorVisibility>? ActorVisibilityArray;

	public ITalkItemStyle? Style;

	public IShowTalkCameraMotion? CameraMotion;

	public ITalkItemAutoPlayConfig? AutoPlayConfig;

	public bool? NoMouthAnim;

	public float? OtherIsTypingDuration;
}
