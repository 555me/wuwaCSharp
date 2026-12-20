using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItem
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItem Instance;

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

	public virtual ETalkItemType? Type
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

	public virtual int Id => Instance.Id;

	public virtual int? PlotLineId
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

	public virtual string? PlotLineKey => Instance.PlotLineKey;

	public virtual string Name => Instance.Name;

	public virtual bool? _Folded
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

	public virtual EEditFlag? _EditFlag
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

	public virtual int? WhoId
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

	public virtual int? TextId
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

	public virtual string? TidTalk => Instance.TidTalk;

	public virtual float? WaitTime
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

	public virtual ICaptionParam? CaptionParams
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

	public virtual List<ActionInfo>? Actions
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

	public virtual List<ITalkOption>? Options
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

	public virtual ITalkOptionHintText? OptionHintText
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

	public virtual PlayMontage? Montage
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

	public virtual ICameraData? CameraData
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

	public virtual SetFlowTemplate? FlowTemplate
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

	public virtual List<SetFlowTemplate>? FlowTemplateList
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

	public virtual List<IMontageData>? ActorMontageArray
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

	public virtual List<IActorFaceExpression>? ActorFaceExpressionArray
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

	public virtual List<IActorLookAt>? ActorLookAtArray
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

	public virtual List<IActorTurnTo>? ActorTurnToArray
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

	public virtual Aki.TDConfigMgr.Action.IPostAkEventType TalkAkEvent
	{
		get
		{
			if (_TalkAkEventInited)
			{
				return _TalkAkEventCache;
			}
			_TalkAkEventInited = true;
			_TalkAkEventCache = ActionReadHelper.ReadITalkItem_TalkAkEvent(Instance);
			return _TalkAkEventCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IPostAkEventType TalkEndAkEvent
	{
		get
		{
			if (_TalkEndAkEventInited)
			{
				return _TalkEndAkEventCache;
			}
			_TalkEndAkEventInited = true;
			_TalkEndAkEventCache = ActionReadHelper.ReadITalkItem_TalkEndAkEvent(Instance);
			return _TalkEndAkEventCache;
		}
	}

	public virtual IUniversalTone? UniversalTone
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

	public virtual Aki.TDConfigMgr.Action.ITalkBackground BackgroundConfig
	{
		get
		{
			if (_BackgroundConfigInited)
			{
				return _BackgroundConfigCache;
			}
			_BackgroundConfigInited = true;
			_BackgroundConfigCache = ActionReadHelper.ReadITalkItem_BackgroundConfig(Instance);
			return _BackgroundConfigCache;
		}
	}

	public virtual bool? PlayVoice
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

	public virtual ITimeLimitOptionGroup? TimeLimitOptionGroup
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

	public virtual IGamepadShakeInTalk? GamepadShake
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

	public virtual List<ActionInfo>? IntroActions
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

	public virtual List<IActorFxEmote>? ActorFxEmoteArray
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

	public virtual List<Aki.TDConfigMgr.Action.ITalkEffectActionType>? TalkEffectArray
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
			_TalkEffectArrayCache = ActionReadHelper.ReadITalkItem_TalkEffectArray(Instance);
			return _TalkEffectArrayCache;
		}
	}

	public virtual List<IActorVisibility>? ActorVisibilityArray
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

	public static ITalkItem Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItem
		{
			Instance = instance.Value
		};
	}
}
