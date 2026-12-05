using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemVisualNovelTalkT
{
	public ETalkItemType Type { get; set; }

	public int Id { get; set; }

	public int PlotLineId { get; set; }

	public string PlotLineKey { get; set; }

	public string Name { get; set; }

	public bool _Folded { get; set; }

	public EEditFlag _EditFlag { get; set; }

	public int WhoId { get; set; }

	public int TextId { get; set; }

	public string TidTalk { get; set; }

	public float WaitTime { get; set; }

	public ICaptionParamT CaptionParams { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public List<ITalkOptionT> Options { get; set; }

	public IPlayMontageT Montage { get; set; }

	public ICameraDataT CameraData { get; set; }

	public ISetFlowTemplateT FlowTemplate { get; set; }

	public List<ISetFlowTemplateT> FlowTemplateList { get; set; }

	public List<IMontageDataT> ActorMontageArray { get; set; }

	public List<IActorFaceExpressionT> ActorFaceExpressionArray { get; set; }

	public List<IActorLookAtT> ActorLookAtArray { get; set; }

	public List<IActorTurnToT> ActorTurnToArray { get; set; }

	public TPostAkEventUnion TalkAkEvent { get; set; }

	public TPostAkEventUnion TalkEndAkEvent { get; set; }

	public IUniversalToneT UniversalTone { get; set; }

	public TTalkBackgroundUnion BackgroundConfig { get; set; }

	public bool PlayVoice { get; set; }

	public ITimeLimitOptionGroupT TimeLimitOptionGroup { get; set; }

	public IGamepadShakeInTalkT GamepadShake { get; set; }

	public List<IActionInfoT> IntroActions { get; set; }

	public List<IActorFxEmoteT> ActorFxEmoteArray { get; set; }

	public List<TTalkEffectActionUnion> TalkEffectArray { get; set; }

	public List<IActorVisibilityT> ActorVisibilityArray { get; set; }

	public EVisualNovelOptionInteractionType OptionInteractionType { get; set; }

	public TVisualNovelOptionGroupConfigUnion OptionGroup { get; set; }

	public float DialogDelay { get; set; }

	public bool ClickShowFull { get; set; }

	public string Interjection { get; set; }

	public IVisualNovelPortraitTransformT Transform { get; set; }

	public IVisualNovelRoleConfigT RoleConfig { get; set; }

	public TVisualNovelBackgroundUnion VisualNovelBackgroundConfig { get; set; }

	public TVisualNovelCgUnion CgConfig { get; set; }

	public TVisualNovelDisplayItemUnion DisplayItemConfig { get; set; }

	public int PlotKeyId { get; set; }

	public List<TVisualNovelPerformanceUnion> StartPerformances { get; set; }

	public List<TVisualNovelPerformanceUnion> EndPerformances { get; set; }

	public uint NullMask { get; set; }

	public ITalkItemVisualNovelTalkT()
	{
		Type = ETalkItemType.Talk;
		Id = 0;
		PlotLineId = 0;
		PlotLineKey = null;
		Name = null;
		_Folded = false;
		_EditFlag = EEditFlag.Add;
		WhoId = 0;
		TextId = 0;
		TidTalk = null;
		WaitTime = 0f;
		CaptionParams = null;
		Actions = null;
		Options = null;
		Montage = null;
		CameraData = null;
		FlowTemplate = null;
		FlowTemplateList = null;
		ActorMontageArray = null;
		ActorFaceExpressionArray = null;
		ActorLookAtArray = null;
		ActorTurnToArray = null;
		TalkAkEvent = null;
		TalkEndAkEvent = null;
		UniversalTone = null;
		BackgroundConfig = null;
		PlayVoice = false;
		TimeLimitOptionGroup = null;
		GamepadShake = null;
		IntroActions = null;
		ActorFxEmoteArray = null;
		TalkEffectArray = null;
		ActorVisibilityArray = null;
		OptionInteractionType = EVisualNovelOptionInteractionType.HideAndAutoSelect;
		OptionGroup = null;
		DialogDelay = 0f;
		ClickShowFull = false;
		Interjection = null;
		Transform = null;
		RoleConfig = null;
		VisualNovelBackgroundConfig = null;
		CgConfig = null;
		DisplayItemConfig = null;
		PlotKeyId = 0;
		StartPerformances = null;
		EndPerformances = null;
		NullMask = 0u;
	}
}
