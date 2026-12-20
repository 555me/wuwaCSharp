using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemVisualNovelTalk : ITalkItem
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemVisualNovelTalk Instance;

	private ICaptionParam? _CaptionParamsCache;

	private bool _CaptionParamsInited;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	private List<ITalkOption>? _OptionsCache;

	private bool _OptionsInited;

	private ITalkOptionHintText? _OptionHintTextCache;

	private bool _OptionHintTextInited;

	private PlayMontage? _MontageCache;

	private bool _MontageInited;

	private ICameraData? _CameraDataCache;

	private bool _CameraDataInited;

	private SetFlowTemplate? _FlowTemplateCache;

	private bool _FlowTemplateInited;

	private List<SetFlowTemplate>? _FlowTemplateListCache;

	private bool _FlowTemplateListInited;

	private List<IMontageData>? _ActorMontageArrayCache;

	private bool _ActorMontageArrayInited;

	private List<IActorFaceExpression>? _ActorFaceExpressionArrayCache;

	private bool _ActorFaceExpressionArrayInited;

	private List<IActorLookAt>? _ActorLookAtArrayCache;

	private bool _ActorLookAtArrayInited;

	private List<IActorTurnTo>? _ActorTurnToArrayCache;

	private bool _ActorTurnToArrayInited;

	private Aki.TDConfigMgr.Action.IPostAkEventType _TalkAkEventCache;

	private bool _TalkAkEventInited;

	private Aki.TDConfigMgr.Action.IPostAkEventType _TalkEndAkEventCache;

	private bool _TalkEndAkEventInited;

	private IUniversalTone? _UniversalToneCache;

	private bool _UniversalToneInited;

	private Aki.TDConfigMgr.Action.ITalkBackground _BackgroundConfigCache;

	private bool _BackgroundConfigInited;

	private ITimeLimitOptionGroup? _TimeLimitOptionGroupCache;

	private bool _TimeLimitOptionGroupInited;

	private IGamepadShakeInTalk? _GamepadShakeCache;

	private bool _GamepadShakeInited;

	private List<ActionInfo>? _IntroActionsCache;

	private bool _IntroActionsInited;

	private List<IActorFxEmote>? _ActorFxEmoteArrayCache;

	private bool _ActorFxEmoteArrayInited;

	private List<Aki.TDConfigMgr.Action.ITalkEffectActionType>? _TalkEffectArrayCache;

	private bool _TalkEffectArrayInited;

	private List<IActorVisibility>? _ActorVisibilityArrayCache;

	private bool _ActorVisibilityArrayInited;

	private Aki.TDConfigMgr.Action.IVisualNovelOptionGroupConfigBase _OptionGroupCache;

	private bool _OptionGroupInited;

	private IVisualNovelPortraitTransform? _TransformCache;

	private bool _TransformInited;

	private IVisualNovelRoleConfig? _RoleConfigCache;

	private bool _RoleConfigInited;

	private Aki.TDConfigMgr.Action.IVisualNovelBackgroundBase _VisualNovelBackgroundConfigCache;

	private bool _VisualNovelBackgroundConfigInited;

	private Aki.TDConfigMgr.Action.IVisualNovelCgBase _CgConfigCache;

	private bool _CgConfigInited;

	private Aki.TDConfigMgr.Action.IVisualNovelDisplayItemBase _DisplayItemConfigCache;

	private bool _DisplayItemConfigInited;

	private List<Aki.TDConfigMgr.Action.IVisualNovelPerformanceBase>? _StartPerformancesCache;

	private bool _StartPerformancesInited;

	private List<Aki.TDConfigMgr.Action.IVisualNovelPerformanceBase>? _EndPerformancesCache;

	private bool _EndPerformancesInited;

	public override ETalkItemType? Type
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ETalkItemType)Instance.Type;
		}
	}

	public override int Id => Instance.Id;

	public override int? PlotLineId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.PlotLineId;
		}
	}

	public override string? PlotLineKey => Instance.PlotLineKey;

	public override string Name => Instance.Name;

	public override bool? _Folded
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance._Folded;
		}
	}

	public override EEditFlag? _EditFlag
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return (EEditFlag)Instance._EditFlag;
		}
	}

	public override int? WhoId
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.WhoId;
		}
	}

	public override int? TextId
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.TextId;
		}
	}

	public override string? TidTalk => Instance.TidTalk;

	public override float? WaitTime
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.WaitTime;
		}
	}

	public override ICaptionParam? CaptionParams
	{
		get
		{
			if (_CaptionParamsInited)
			{
				return _CaptionParamsCache;
			}
			_CaptionParamsInited = true;
			_CaptionParamsCache = ICaptionParam.Create(Instance.CaptionParams);
			return _CaptionParamsCache;
		}
	}

	public override List<ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public override List<ITalkOption>? Options
	{
		get
		{
			if (_OptionsInited)
			{
				return _OptionsCache;
			}
			_OptionsInited = true;
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			int optionsLength = Instance.OptionsLength;
			_OptionsCache = new List<ITalkOption>(optionsLength);
			for (int i = 0; i < optionsLength; i++)
			{
				_OptionsCache.Add(ITalkOption.Create(Instance.Options(i)));
			}
			return _OptionsCache;
		}
	}

	public override ITalkOptionHintText? OptionHintText
	{
		get
		{
			if (_OptionHintTextInited)
			{
				return _OptionHintTextCache;
			}
			_OptionHintTextInited = true;
			_OptionHintTextCache = ITalkOptionHintText.Create(Instance.OptionHintText);
			return _OptionHintTextCache;
		}
	}

	public override PlayMontage? Montage
	{
		get
		{
			if (_MontageInited)
			{
				return _MontageCache;
			}
			_MontageInited = true;
			_MontageCache = PlayMontage.Create(Instance.Montage);
			return _MontageCache;
		}
	}

	public override ICameraData? CameraData
	{
		get
		{
			if (_CameraDataInited)
			{
				return _CameraDataCache;
			}
			_CameraDataInited = true;
			_CameraDataCache = ICameraData.Create(Instance.CameraData);
			return _CameraDataCache;
		}
	}

	public override SetFlowTemplate? FlowTemplate
	{
		get
		{
			if (_FlowTemplateInited)
			{
				return _FlowTemplateCache;
			}
			_FlowTemplateInited = true;
			_FlowTemplateCache = SetFlowTemplate.Create(Instance.FlowTemplate);
			return _FlowTemplateCache;
		}
	}

	public override List<SetFlowTemplate>? FlowTemplateList
	{
		get
		{
			if (_FlowTemplateListInited)
			{
				return _FlowTemplateListCache;
			}
			_FlowTemplateListInited = true;
			if ((Instance.NullMask & 0x200) == 0)
			{
				return null;
			}
			int flowTemplateListLength = Instance.FlowTemplateListLength;
			_FlowTemplateListCache = new List<SetFlowTemplate>(flowTemplateListLength);
			for (int i = 0; i < flowTemplateListLength; i++)
			{
				_FlowTemplateListCache.Add(SetFlowTemplate.Create(Instance.FlowTemplateList(i)));
			}
			return _FlowTemplateListCache;
		}
	}

	public override List<IMontageData>? ActorMontageArray
	{
		get
		{
			if (_ActorMontageArrayInited)
			{
				return _ActorMontageArrayCache;
			}
			_ActorMontageArrayInited = true;
			if ((Instance.NullMask & 0x400) == 0)
			{
				return null;
			}
			int actorMontageArrayLength = Instance.ActorMontageArrayLength;
			_ActorMontageArrayCache = new List<IMontageData>(actorMontageArrayLength);
			for (int i = 0; i < actorMontageArrayLength; i++)
			{
				_ActorMontageArrayCache.Add(IMontageData.Create(Instance.ActorMontageArray(i)));
			}
			return _ActorMontageArrayCache;
		}
	}

	public override List<IActorFaceExpression>? ActorFaceExpressionArray
	{
		get
		{
			if (_ActorFaceExpressionArrayInited)
			{
				return _ActorFaceExpressionArrayCache;
			}
			_ActorFaceExpressionArrayInited = true;
			if ((Instance.NullMask & 0x800) == 0)
			{
				return null;
			}
			int actorFaceExpressionArrayLength = Instance.ActorFaceExpressionArrayLength;
			_ActorFaceExpressionArrayCache = new List<IActorFaceExpression>(actorFaceExpressionArrayLength);
			for (int i = 0; i < actorFaceExpressionArrayLength; i++)
			{
				_ActorFaceExpressionArrayCache.Add(IActorFaceExpression.Create(Instance.ActorFaceExpressionArray(i)));
			}
			return _ActorFaceExpressionArrayCache;
		}
	}

	public override List<IActorLookAt>? ActorLookAtArray
	{
		get
		{
			if (_ActorLookAtArrayInited)
			{
				return _ActorLookAtArrayCache;
			}
			_ActorLookAtArrayInited = true;
			if ((Instance.NullMask & 0x1000) == 0)
			{
				return null;
			}
			int actorLookAtArrayLength = Instance.ActorLookAtArrayLength;
			_ActorLookAtArrayCache = new List<IActorLookAt>(actorLookAtArrayLength);
			for (int i = 0; i < actorLookAtArrayLength; i++)
			{
				_ActorLookAtArrayCache.Add(IActorLookAt.Create(Instance.ActorLookAtArray(i)));
			}
			return _ActorLookAtArrayCache;
		}
	}

	public override List<IActorTurnTo>? ActorTurnToArray
	{
		get
		{
			if (_ActorTurnToArrayInited)
			{
				return _ActorTurnToArrayCache;
			}
			_ActorTurnToArrayInited = true;
			if ((Instance.NullMask & 0x2000) == 0)
			{
				return null;
			}
			int actorTurnToArrayLength = Instance.ActorTurnToArrayLength;
			_ActorTurnToArrayCache = new List<IActorTurnTo>(actorTurnToArrayLength);
			for (int i = 0; i < actorTurnToArrayLength; i++)
			{
				_ActorTurnToArrayCache.Add(IActorTurnTo.Create(Instance.ActorTurnToArray(i)));
			}
			return _ActorTurnToArrayCache;
		}
	}

	public override Aki.TDConfigMgr.Action.IPostAkEventType TalkAkEvent
	{
		get
		{
			if (_TalkAkEventInited)
			{
				return _TalkAkEventCache;
			}
			_TalkAkEventInited = true;
			_TalkAkEventCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_TalkAkEvent(Instance);
			return _TalkAkEventCache;
		}
	}

	public override Aki.TDConfigMgr.Action.IPostAkEventType TalkEndAkEvent
	{
		get
		{
			if (_TalkEndAkEventInited)
			{
				return _TalkEndAkEventCache;
			}
			_TalkEndAkEventInited = true;
			_TalkEndAkEventCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_TalkEndAkEvent(Instance);
			return _TalkEndAkEventCache;
		}
	}

	public override IUniversalTone? UniversalTone
	{
		get
		{
			if (_UniversalToneInited)
			{
				return _UniversalToneCache;
			}
			_UniversalToneInited = true;
			_UniversalToneCache = IUniversalTone.Create(Instance.UniversalTone);
			return _UniversalToneCache;
		}
	}

	public override Aki.TDConfigMgr.Action.ITalkBackground BackgroundConfig
	{
		get
		{
			if (_BackgroundConfigInited)
			{
				return _BackgroundConfigCache;
			}
			_BackgroundConfigInited = true;
			_BackgroundConfigCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_BackgroundConfig(Instance);
			return _BackgroundConfigCache;
		}
	}

	public override bool? PlayVoice
	{
		get
		{
			if ((Instance.NullMask & 0x4000) == 0)
			{
				return null;
			}
			return Instance.PlayVoice;
		}
	}

	public override ITimeLimitOptionGroup? TimeLimitOptionGroup
	{
		get
		{
			if (_TimeLimitOptionGroupInited)
			{
				return _TimeLimitOptionGroupCache;
			}
			_TimeLimitOptionGroupInited = true;
			_TimeLimitOptionGroupCache = ITimeLimitOptionGroup.Create(Instance.TimeLimitOptionGroup);
			return _TimeLimitOptionGroupCache;
		}
	}

	public override IGamepadShakeInTalk? GamepadShake
	{
		get
		{
			if (_GamepadShakeInited)
			{
				return _GamepadShakeCache;
			}
			_GamepadShakeInited = true;
			_GamepadShakeCache = IGamepadShakeInTalk.Create(Instance.GamepadShake);
			return _GamepadShakeCache;
		}
	}

	public override List<ActionInfo>? IntroActions
	{
		get
		{
			if (_IntroActionsInited)
			{
				return _IntroActionsCache;
			}
			_IntroActionsInited = true;
			if ((Instance.NullMask & 0x8000) == 0)
			{
				return null;
			}
			int introActionsLength = Instance.IntroActionsLength;
			_IntroActionsCache = new List<ActionInfo>(introActionsLength);
			for (int i = 0; i < introActionsLength; i++)
			{
				_IntroActionsCache.Add(ActionInfo.Create(Instance.IntroActions(i)));
			}
			return _IntroActionsCache;
		}
	}

	public override List<IActorFxEmote>? ActorFxEmoteArray
	{
		get
		{
			if (_ActorFxEmoteArrayInited)
			{
				return _ActorFxEmoteArrayCache;
			}
			_ActorFxEmoteArrayInited = true;
			if ((Instance.NullMask & 0x10000) == 0)
			{
				return null;
			}
			int actorFxEmoteArrayLength = Instance.ActorFxEmoteArrayLength;
			_ActorFxEmoteArrayCache = new List<IActorFxEmote>(actorFxEmoteArrayLength);
			for (int i = 0; i < actorFxEmoteArrayLength; i++)
			{
				_ActorFxEmoteArrayCache.Add(IActorFxEmote.Create(Instance.ActorFxEmoteArray(i)));
			}
			return _ActorFxEmoteArrayCache;
		}
	}

	public override List<Aki.TDConfigMgr.Action.ITalkEffectActionType>? TalkEffectArray
	{
		get
		{
			if (_TalkEffectArrayInited)
			{
				return _TalkEffectArrayCache;
			}
			_TalkEffectArrayInited = true;
			if ((Instance.NullMask & 0x20000) == 0)
			{
				return null;
			}
			_TalkEffectArrayCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_TalkEffectArray(Instance);
			return _TalkEffectArrayCache;
		}
	}

	public override List<IActorVisibility>? ActorVisibilityArray
	{
		get
		{
			if (_ActorVisibilityArrayInited)
			{
				return _ActorVisibilityArrayCache;
			}
			_ActorVisibilityArrayInited = true;
			if ((Instance.NullMask & 0x40000) == 0)
			{
				return null;
			}
			int actorVisibilityArrayLength = Instance.ActorVisibilityArrayLength;
			_ActorVisibilityArrayCache = new List<IActorVisibility>(actorVisibilityArrayLength);
			for (int i = 0; i < actorVisibilityArrayLength; i++)
			{
				_ActorVisibilityArrayCache.Add(IActorVisibility.Create(Instance.ActorVisibilityArray(i)));
			}
			return _ActorVisibilityArrayCache;
		}
	}

	public virtual EVisualNovelOptionInteractionType? OptionInteractionType
	{
		get
		{
			if ((Instance.NullMask & 0x80000) == 0)
			{
				return null;
			}
			return (EVisualNovelOptionInteractionType)Instance.OptionInteractionType;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IVisualNovelOptionGroupConfigBase OptionGroup
	{
		get
		{
			if (_OptionGroupInited)
			{
				return _OptionGroupCache;
			}
			_OptionGroupInited = true;
			_OptionGroupCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_OptionGroup(Instance);
			return _OptionGroupCache;
		}
	}

	public virtual float? DialogDelay
	{
		get
		{
			if ((Instance.NullMask & 0x100000) == 0)
			{
				return null;
			}
			return Instance.DialogDelay;
		}
	}

	public virtual bool? ClickShowFull
	{
		get
		{
			if ((Instance.NullMask & 0x200000) == 0)
			{
				return null;
			}
			return Instance.ClickShowFull;
		}
	}

	public virtual string? Interjection => Instance.Interjection;

	public virtual IVisualNovelPortraitTransform? Transform
	{
		get
		{
			if (_TransformInited)
			{
				return _TransformCache;
			}
			_TransformInited = true;
			_TransformCache = IVisualNovelPortraitTransform.Create(Instance.Transform);
			return _TransformCache;
		}
	}

	public virtual IVisualNovelRoleConfig? RoleConfig
	{
		get
		{
			if (_RoleConfigInited)
			{
				return _RoleConfigCache;
			}
			_RoleConfigInited = true;
			_RoleConfigCache = IVisualNovelRoleConfig.Create(Instance.RoleConfig);
			return _RoleConfigCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IVisualNovelBackgroundBase VisualNovelBackgroundConfig
	{
		get
		{
			if (_VisualNovelBackgroundConfigInited)
			{
				return _VisualNovelBackgroundConfigCache;
			}
			_VisualNovelBackgroundConfigInited = true;
			_VisualNovelBackgroundConfigCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_VisualNovelBackgroundConfig(Instance);
			return _VisualNovelBackgroundConfigCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IVisualNovelCgBase CgConfig
	{
		get
		{
			if (_CgConfigInited)
			{
				return _CgConfigCache;
			}
			_CgConfigInited = true;
			_CgConfigCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_CgConfig(Instance);
			return _CgConfigCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IVisualNovelDisplayItemBase DisplayItemConfig
	{
		get
		{
			if (_DisplayItemConfigInited)
			{
				return _DisplayItemConfigCache;
			}
			_DisplayItemConfigInited = true;
			_DisplayItemConfigCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_DisplayItemConfig(Instance);
			return _DisplayItemConfigCache;
		}
	}

	public virtual int? PlotKeyId
	{
		get
		{
			if ((Instance.NullMask & 0x400000) == 0)
			{
				return null;
			}
			return Instance.PlotKeyId;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.IVisualNovelPerformanceBase>? StartPerformances
	{
		get
		{
			if (_StartPerformancesInited)
			{
				return _StartPerformancesCache;
			}
			_StartPerformancesInited = true;
			if ((Instance.NullMask & 0x800000) == 0)
			{
				return null;
			}
			_StartPerformancesCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_StartPerformances(Instance);
			return _StartPerformancesCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.IVisualNovelPerformanceBase>? EndPerformances
	{
		get
		{
			if (_EndPerformancesInited)
			{
				return _EndPerformancesCache;
			}
			_EndPerformancesInited = true;
			if ((Instance.NullMask & 0x1000000) == 0)
			{
				return null;
			}
			_EndPerformancesCache = ActionReadHelper.ReadITalkItemVisualNovelTalk_EndPerformances(Instance);
			return _EndPerformancesCache;
		}
	}

	public static ITalkItemVisualNovelTalk Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemVisualNovelTalk? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemVisualNovelTalk
		{
			Instance = instance.Value
		};
	}
}
