using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemVisualNovelTalk : ITalkItem
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemVisualNovelTalk? FbInstance;

	protected new ITalkItemVisualNovelTalk_SetValue? PocoInterface;

	private ulong _SetMark;

	private ICaptionParam _CaptionParamsCache;

	private bool _CaptionParamsInited;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	private List<ITalkOption>? _OptionsCache;

	private bool _OptionsInited;

	private ITalkOptionHintText _OptionHintTextCache;

	private bool _OptionHintTextInited;

	private PlayMontage _MontageCache;

	private bool _MontageInited;

	private ICameraData _CameraDataCache;

	private bool _CameraDataInited;

	private SetFlowTemplate _FlowTemplateCache;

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

	private IUniversalTone _UniversalToneCache;

	private bool _UniversalToneInited;

	private ITimeLimitOptionGroup _TimeLimitOptionGroupCache;

	private bool _TimeLimitOptionGroupInited;

	private IGamepadShakeInTalk _GamepadShakeCache;

	private bool _GamepadShakeInited;

	private List<ActionInfo>? _IntroActionsCache;

	private bool _IntroActionsInited;

	private List<IActorFxEmote>? _ActorFxEmoteArrayCache;

	private bool _ActorFxEmoteArrayInited;

	private List<IActorVisibility>? _ActorVisibilityArrayCache;

	private bool _ActorVisibilityArrayInited;

	private IVisualNovelPortraitTransform _TransformCache;

	private bool _TransformInited;

	private IVisualNovelRoleConfig _RoleConfigCache;

	private bool _RoleConfigInited;

	public override ETalkItemType? Type
	{
		get
		{
			if ((_SetMark & 1) != 0L)
			{
				return PocoInterface.Type;
			}
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			return PocoInterface?.Type;
		}
		set
		{
			_SetMark |= 1uL;
			GetOrCreatePoco().Type = value;
		}
	}

	public override int Id
	{
		get
		{
			if ((_SetMark & 2) != 0L)
			{
				return PocoInterface.Id;
			}
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			_SetMark |= 2uL;
			GetOrCreatePoco().Id = value;
		}
	}

	public override int? PlotLineId
	{
		get
		{
			if ((_SetMark & 4) != 0L)
			{
				return PocoInterface.PlotLineId;
			}
			if (FbInstance != null)
			{
				return FbInstance.PlotLineId;
			}
			return PocoInterface?.PlotLineId;
		}
		set
		{
			_SetMark |= 4uL;
			GetOrCreatePoco().PlotLineId = value;
		}
	}

	public override string? PlotLineKey
	{
		get
		{
			if ((_SetMark & 8) != 0L)
			{
				return PocoInterface.PlotLineKey;
			}
			if (FbInstance != null)
			{
				return FbInstance.PlotLineKey;
			}
			return PocoInterface?.PlotLineKey;
		}
		set
		{
			_SetMark |= 8uL;
			GetOrCreatePoco().PlotLineKey = value;
		}
	}

	public override string Name
	{
		get
		{
			if ((_SetMark & 0x10) != 0L)
			{
				return PocoInterface.Name;
			}
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			_SetMark |= 16uL;
			GetOrCreatePoco().Name = value;
		}
	}

	public override bool? _Folded
	{
		get
		{
			if ((_SetMark & 0x20) != 0L)
			{
				return PocoInterface._folded;
			}
			if (FbInstance != null)
			{
				return FbInstance._Folded;
			}
			return PocoInterface?._folded;
		}
		set
		{
			_SetMark |= 32uL;
			GetOrCreatePoco()._folded = value;
		}
	}

	public override EEditFlag? _EditFlag
	{
		get
		{
			if ((_SetMark & 0x40) != 0L)
			{
				return PocoInterface._editFlag;
			}
			if (FbInstance != null)
			{
				return FbInstance._EditFlag;
			}
			return PocoInterface?._editFlag;
		}
		set
		{
			_SetMark |= 64uL;
			GetOrCreatePoco()._editFlag = value;
		}
	}

	public override int? WhoId
	{
		get
		{
			if ((_SetMark & 0x80) != 0L)
			{
				return PocoInterface.WhoId;
			}
			if (FbInstance != null)
			{
				return FbInstance.WhoId;
			}
			return PocoInterface?.WhoId;
		}
		set
		{
			_SetMark |= 128uL;
			GetOrCreatePoco().WhoId = value;
		}
	}

	public override int? TextId
	{
		get
		{
			if ((_SetMark & 0x100) != 0L)
			{
				return PocoInterface.TextId;
			}
			if (FbInstance != null)
			{
				return FbInstance.TextId;
			}
			return PocoInterface?.TextId;
		}
		set
		{
			_SetMark |= 256uL;
			GetOrCreatePoco().TextId = value;
		}
	}

	public override string? TidTalk
	{
		get
		{
			if ((_SetMark & 0x200) != 0L)
			{
				return PocoInterface.TidTalk;
			}
			if (FbInstance != null)
			{
				return FbInstance.TidTalk;
			}
			return PocoInterface?.TidTalk;
		}
		set
		{
			_SetMark |= 512uL;
			GetOrCreatePoco().TidTalk = value;
		}
	}

	public override float? WaitTime
	{
		get
		{
			if ((_SetMark & 0x400) != 0L)
			{
				return PocoInterface.WaitTime;
			}
			if (FbInstance != null)
			{
				return FbInstance.WaitTime;
			}
			return PocoInterface?.WaitTime;
		}
		set
		{
			_SetMark |= 1024uL;
			GetOrCreatePoco().WaitTime = value;
		}
	}

	public override ICaptionParam? CaptionParams
	{
		get
		{
			if ((_SetMark & 0x800) != 0L)
			{
				return PocoInterface.CaptionParams;
			}
			if (_CaptionParamsInited)
			{
				return _CaptionParamsCache;
			}
			_CaptionParamsInited = true;
			if (FbInstance != null)
			{
				_CaptionParamsCache = ICaptionParam.Create(FbInstance.CaptionParams);
			}
			else
			{
				_CaptionParamsCache = PocoInterface?.CaptionParams;
			}
			return _CaptionParamsCache;
		}
		set
		{
			_SetMark |= 2048uL;
			GetOrCreatePoco().CaptionParams = value;
			_CaptionParamsInited = false;
		}
	}

	public override List<ActionInfo>? Actions
	{
		get
		{
			if ((_SetMark & 0x1000) != 0L)
			{
				return PocoInterface.Actions;
			}
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			_SetMark |= 4096uL;
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	public override List<ITalkOption>? Options
	{
		get
		{
			if ((_SetMark & 0x2000) != 0L)
			{
				return PocoInterface.Options;
			}
			if (_OptionsInited)
			{
				return _OptionsCache;
			}
			_OptionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ITalkOption> options = FbInstance.Options;
				if (options != null)
				{
					_OptionsCache = new List<ITalkOption>(options.Count);
					for (int i = 0; i < options.Count; i++)
					{
						_OptionsCache.Add(ITalkOption.Create(options[i]));
					}
				}
			}
			else
			{
				_OptionsCache = PocoInterface?.Options;
			}
			return _OptionsCache;
		}
		set
		{
			_SetMark |= 8192uL;
			GetOrCreatePoco().Options = value;
			_OptionsInited = false;
		}
	}

	public override ITalkOptionHintText? OptionHintText
	{
		get
		{
			if ((_SetMark & 0x4000) != 0L)
			{
				return PocoInterface.OptionHintText;
			}
			if (_OptionHintTextInited)
			{
				return _OptionHintTextCache;
			}
			_OptionHintTextInited = true;
			if (FbInstance != null)
			{
				_OptionHintTextCache = ITalkOptionHintText.Create(FbInstance.OptionHintText);
			}
			else
			{
				_OptionHintTextCache = PocoInterface?.OptionHintText;
			}
			return _OptionHintTextCache;
		}
		set
		{
			_SetMark |= 16384uL;
			GetOrCreatePoco().OptionHintText = value;
			_OptionHintTextInited = false;
		}
	}

	public override PlayMontage? Montage
	{
		get
		{
			if ((_SetMark & 0x8000) != 0L)
			{
				return PocoInterface.Montage;
			}
			if (_MontageInited)
			{
				return _MontageCache;
			}
			_MontageInited = true;
			if (FbInstance != null)
			{
				_MontageCache = PlayMontage.Create(FbInstance.Montage);
			}
			else
			{
				_MontageCache = PocoInterface?.Montage;
			}
			return _MontageCache;
		}
		set
		{
			_SetMark |= 32768uL;
			GetOrCreatePoco().Montage = value;
			_MontageInited = false;
		}
	}

	public override ICameraData? CameraData
	{
		get
		{
			if ((_SetMark & 0x10000) != 0L)
			{
				return PocoInterface.CameraData;
			}
			if (_CameraDataInited)
			{
				return _CameraDataCache;
			}
			_CameraDataInited = true;
			if (FbInstance != null)
			{
				_CameraDataCache = ICameraData.Create(FbInstance.CameraData);
			}
			else
			{
				_CameraDataCache = PocoInterface?.CameraData;
			}
			return _CameraDataCache;
		}
		set
		{
			_SetMark |= 65536uL;
			GetOrCreatePoco().CameraData = value;
			_CameraDataInited = false;
		}
	}

	public override SetFlowTemplate? FlowTemplate
	{
		get
		{
			if ((_SetMark & 0x20000) != 0L)
			{
				return PocoInterface.FlowTemplate;
			}
			if (_FlowTemplateInited)
			{
				return _FlowTemplateCache;
			}
			_FlowTemplateInited = true;
			if (FbInstance != null)
			{
				_FlowTemplateCache = SetFlowTemplate.Create(FbInstance.FlowTemplate);
			}
			else
			{
				_FlowTemplateCache = PocoInterface?.FlowTemplate;
			}
			return _FlowTemplateCache;
		}
		set
		{
			_SetMark |= 131072uL;
			GetOrCreatePoco().FlowTemplate = value;
			_FlowTemplateInited = false;
		}
	}

	public override List<SetFlowTemplate>? FlowTemplateList
	{
		get
		{
			if ((_SetMark & 0x40000) != 0L)
			{
				return PocoInterface.FlowTemplateList;
			}
			if (_FlowTemplateListInited)
			{
				return _FlowTemplateListCache;
			}
			_FlowTemplateListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.SetFlowTemplate> flowTemplateList = FbInstance.FlowTemplateList;
				if (flowTemplateList != null)
				{
					_FlowTemplateListCache = new List<SetFlowTemplate>(flowTemplateList.Count);
					for (int i = 0; i < flowTemplateList.Count; i++)
					{
						_FlowTemplateListCache.Add(SetFlowTemplate.Create(flowTemplateList[i]));
					}
				}
			}
			else
			{
				_FlowTemplateListCache = PocoInterface?.FlowTemplateList;
			}
			return _FlowTemplateListCache;
		}
		set
		{
			_SetMark |= 262144uL;
			GetOrCreatePoco().FlowTemplateList = value;
			_FlowTemplateListInited = false;
		}
	}

	public override List<IMontageData>? ActorMontageArray
	{
		get
		{
			if ((_SetMark & 0x80000) != 0L)
			{
				return PocoInterface.ActorMontageArray;
			}
			if (_ActorMontageArrayInited)
			{
				return _ActorMontageArrayCache;
			}
			_ActorMontageArrayInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IMontageData> actorMontageArray = FbInstance.ActorMontageArray;
				if (actorMontageArray != null)
				{
					_ActorMontageArrayCache = new List<IMontageData>(actorMontageArray.Count);
					for (int i = 0; i < actorMontageArray.Count; i++)
					{
						_ActorMontageArrayCache.Add(IMontageData.Create(actorMontageArray[i]));
					}
				}
			}
			else
			{
				_ActorMontageArrayCache = PocoInterface?.ActorMontageArray;
			}
			return _ActorMontageArrayCache;
		}
		set
		{
			_SetMark |= 524288uL;
			GetOrCreatePoco().ActorMontageArray = value;
			_ActorMontageArrayInited = false;
		}
	}

	public override List<IActorFaceExpression>? ActorFaceExpressionArray
	{
		get
		{
			if ((_SetMark & 0x100000) != 0L)
			{
				return PocoInterface.ActorFaceExpressionArray;
			}
			if (_ActorFaceExpressionArrayInited)
			{
				return _ActorFaceExpressionArrayCache;
			}
			_ActorFaceExpressionArrayInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorFaceExpression> actorFaceExpressionArray = FbInstance.ActorFaceExpressionArray;
				if (actorFaceExpressionArray != null)
				{
					_ActorFaceExpressionArrayCache = new List<IActorFaceExpression>(actorFaceExpressionArray.Count);
					for (int i = 0; i < actorFaceExpressionArray.Count; i++)
					{
						_ActorFaceExpressionArrayCache.Add(IActorFaceExpression.Create(actorFaceExpressionArray[i]));
					}
				}
			}
			else
			{
				_ActorFaceExpressionArrayCache = PocoInterface?.ActorFaceExpressionArray;
			}
			return _ActorFaceExpressionArrayCache;
		}
		set
		{
			_SetMark |= 1048576uL;
			GetOrCreatePoco().ActorFaceExpressionArray = value;
			_ActorFaceExpressionArrayInited = false;
		}
	}

	public override List<IActorLookAt>? ActorLookAtArray
	{
		get
		{
			if ((_SetMark & 0x200000) != 0L)
			{
				return PocoInterface.ActorLookAtArray;
			}
			if (_ActorLookAtArrayInited)
			{
				return _ActorLookAtArrayCache;
			}
			_ActorLookAtArrayInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorLookAt> actorLookAtArray = FbInstance.ActorLookAtArray;
				if (actorLookAtArray != null)
				{
					_ActorLookAtArrayCache = new List<IActorLookAt>(actorLookAtArray.Count);
					for (int i = 0; i < actorLookAtArray.Count; i++)
					{
						_ActorLookAtArrayCache.Add(IActorLookAt.Create(actorLookAtArray[i]));
					}
				}
			}
			else
			{
				_ActorLookAtArrayCache = PocoInterface?.ActorLookAtArray;
			}
			return _ActorLookAtArrayCache;
		}
		set
		{
			_SetMark |= 2097152uL;
			GetOrCreatePoco().ActorLookAtArray = value;
			_ActorLookAtArrayInited = false;
		}
	}

	public override List<IActorTurnTo>? ActorTurnToArray
	{
		get
		{
			if ((_SetMark & 0x400000) != 0L)
			{
				return PocoInterface.ActorTurnToArray;
			}
			if (_ActorTurnToArrayInited)
			{
				return _ActorTurnToArrayCache;
			}
			_ActorTurnToArrayInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorTurnTo> actorTurnToArray = FbInstance.ActorTurnToArray;
				if (actorTurnToArray != null)
				{
					_ActorTurnToArrayCache = new List<IActorTurnTo>(actorTurnToArray.Count);
					for (int i = 0; i < actorTurnToArray.Count; i++)
					{
						_ActorTurnToArrayCache.Add(IActorTurnTo.Create(actorTurnToArray[i]));
					}
				}
			}
			else
			{
				_ActorTurnToArrayCache = PocoInterface?.ActorTurnToArray;
			}
			return _ActorTurnToArrayCache;
		}
		set
		{
			_SetMark |= 4194304uL;
			GetOrCreatePoco().ActorTurnToArray = value;
			_ActorTurnToArrayInited = false;
		}
	}

	public override IPostAkEventType? TalkAkEvent
	{
		get
		{
			if ((_SetMark & 0x800000) != 0L)
			{
				return PocoInterface.TalkAkEvent;
			}
			if (FbInstance != null)
			{
				return FbInstance.TalkAkEvent;
			}
			return PocoInterface?.TalkAkEvent;
		}
		set
		{
			_SetMark |= 8388608uL;
			GetOrCreatePoco().TalkAkEvent = value;
		}
	}

	public override IPostAkEventType? TalkEndAkEvent
	{
		get
		{
			if ((_SetMark & 0x1000000) != 0L)
			{
				return PocoInterface.TalkEndAkEvent;
			}
			if (FbInstance != null)
			{
				return FbInstance.TalkEndAkEvent;
			}
			return PocoInterface?.TalkEndAkEvent;
		}
		set
		{
			_SetMark |= 16777216uL;
			GetOrCreatePoco().TalkEndAkEvent = value;
		}
	}

	public override IUniversalTone? UniversalTone
	{
		get
		{
			if ((_SetMark & 0x2000000) != 0L)
			{
				return PocoInterface.UniversalTone;
			}
			if (_UniversalToneInited)
			{
				return _UniversalToneCache;
			}
			_UniversalToneInited = true;
			if (FbInstance != null)
			{
				_UniversalToneCache = IUniversalTone.Create(FbInstance.UniversalTone);
			}
			else
			{
				_UniversalToneCache = PocoInterface?.UniversalTone;
			}
			return _UniversalToneCache;
		}
		set
		{
			_SetMark |= 33554432uL;
			GetOrCreatePoco().UniversalTone = value;
			_UniversalToneInited = false;
		}
	}

	public override ITalkBackground? BackgroundConfig
	{
		get
		{
			if ((_SetMark & 0x4000000) != 0L)
			{
				return PocoInterface.BackgroundConfig;
			}
			if (FbInstance != null)
			{
				return FbInstance.BackgroundConfig;
			}
			return PocoInterface?.BackgroundConfig;
		}
		set
		{
			_SetMark |= 67108864uL;
			GetOrCreatePoco().BackgroundConfig = value;
		}
	}

	public override bool? PlayVoice
	{
		get
		{
			if ((_SetMark & 0x8000000) != 0L)
			{
				return PocoInterface.PlayVoice;
			}
			if (FbInstance != null)
			{
				return FbInstance.PlayVoice;
			}
			return PocoInterface?.PlayVoice;
		}
		set
		{
			_SetMark |= 134217728uL;
			GetOrCreatePoco().PlayVoice = value;
		}
	}

	public override ITimeLimitOptionGroup? TimeLimitOptionGroup
	{
		get
		{
			if ((_SetMark & 0x10000000) != 0L)
			{
				return PocoInterface.TimeLimitOptionGroup;
			}
			if (_TimeLimitOptionGroupInited)
			{
				return _TimeLimitOptionGroupCache;
			}
			_TimeLimitOptionGroupInited = true;
			if (FbInstance != null)
			{
				_TimeLimitOptionGroupCache = ITimeLimitOptionGroup.Create(FbInstance.TimeLimitOptionGroup);
			}
			else
			{
				_TimeLimitOptionGroupCache = PocoInterface?.TimeLimitOptionGroup;
			}
			return _TimeLimitOptionGroupCache;
		}
		set
		{
			_SetMark |= 268435456uL;
			GetOrCreatePoco().TimeLimitOptionGroup = value;
			_TimeLimitOptionGroupInited = false;
		}
	}

	public override IGamepadShakeInTalk? GamepadShake
	{
		get
		{
			if ((_SetMark & 0x20000000) != 0L)
			{
				return PocoInterface.GamepadShake;
			}
			if (_GamepadShakeInited)
			{
				return _GamepadShakeCache;
			}
			_GamepadShakeInited = true;
			if (FbInstance != null)
			{
				_GamepadShakeCache = IGamepadShakeInTalk.Create(FbInstance.GamepadShake);
			}
			else
			{
				_GamepadShakeCache = PocoInterface?.GamepadShake;
			}
			return _GamepadShakeCache;
		}
		set
		{
			_SetMark |= 536870912uL;
			GetOrCreatePoco().GamepadShake = value;
			_GamepadShakeInited = false;
		}
	}

	public override List<ActionInfo>? IntroActions
	{
		get
		{
			if ((_SetMark & 0x40000000) != 0L)
			{
				return PocoInterface.IntroActions;
			}
			if (_IntroActionsInited)
			{
				return _IntroActionsCache;
			}
			_IntroActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> introActions = FbInstance.IntroActions;
				if (introActions != null)
				{
					_IntroActionsCache = new List<ActionInfo>(introActions.Count);
					for (int i = 0; i < introActions.Count; i++)
					{
						_IntroActionsCache.Add(ActionInfo.Create(introActions[i]));
					}
				}
			}
			else
			{
				_IntroActionsCache = PocoInterface?.IntroActions;
			}
			return _IntroActionsCache;
		}
		set
		{
			_SetMark |= 1073741824uL;
			GetOrCreatePoco().IntroActions = value;
			_IntroActionsInited = false;
		}
	}

	public override List<IActorFxEmote>? ActorFxEmoteArray
	{
		get
		{
			if ((_SetMark & 0x80000000u) != 0L)
			{
				return PocoInterface.ActorFxEmoteArray;
			}
			if (_ActorFxEmoteArrayInited)
			{
				return _ActorFxEmoteArrayCache;
			}
			_ActorFxEmoteArrayInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorFxEmote> actorFxEmoteArray = FbInstance.ActorFxEmoteArray;
				if (actorFxEmoteArray != null)
				{
					_ActorFxEmoteArrayCache = new List<IActorFxEmote>(actorFxEmoteArray.Count);
					for (int i = 0; i < actorFxEmoteArray.Count; i++)
					{
						_ActorFxEmoteArrayCache.Add(IActorFxEmote.Create(actorFxEmoteArray[i]));
					}
				}
			}
			else
			{
				_ActorFxEmoteArrayCache = PocoInterface?.ActorFxEmoteArray;
			}
			return _ActorFxEmoteArrayCache;
		}
		set
		{
			_SetMark |= 2147483648uL;
			GetOrCreatePoco().ActorFxEmoteArray = value;
			_ActorFxEmoteArrayInited = false;
		}
	}

	public override List<ITalkEffectActionType>? TalkEffectArray
	{
		get
		{
			if ((_SetMark & 0x100000000L) != 0L)
			{
				return PocoInterface.TalkEffectArray;
			}
			if (FbInstance != null)
			{
				return FbInstance.TalkEffectArray;
			}
			return PocoInterface?.TalkEffectArray;
		}
		set
		{
			_SetMark |= 4294967296uL;
			GetOrCreatePoco().TalkEffectArray = value;
		}
	}

	public override List<IActorVisibility>? ActorVisibilityArray
	{
		get
		{
			if ((_SetMark & 0x200000000L) != 0L)
			{
				return PocoInterface.ActorVisibilityArray;
			}
			if (_ActorVisibilityArrayInited)
			{
				return _ActorVisibilityArrayCache;
			}
			_ActorVisibilityArrayInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorVisibility> actorVisibilityArray = FbInstance.ActorVisibilityArray;
				if (actorVisibilityArray != null)
				{
					_ActorVisibilityArrayCache = new List<IActorVisibility>(actorVisibilityArray.Count);
					for (int i = 0; i < actorVisibilityArray.Count; i++)
					{
						_ActorVisibilityArrayCache.Add(IActorVisibility.Create(actorVisibilityArray[i]));
					}
				}
			}
			else
			{
				_ActorVisibilityArrayCache = PocoInterface?.ActorVisibilityArray;
			}
			return _ActorVisibilityArrayCache;
		}
		set
		{
			_SetMark |= 8589934592uL;
			GetOrCreatePoco().ActorVisibilityArray = value;
			_ActorVisibilityArrayInited = false;
		}
	}

	public virtual EVisualNovelOptionInteractionType? OptionInteractionType
	{
		get
		{
			if ((_SetMark & 0x400000000L) != 0L)
			{
				return PocoInterface.OptionInteractionType;
			}
			if (FbInstance != null)
			{
				return FbInstance.OptionInteractionType;
			}
			return PocoInterface?.OptionInteractionType;
		}
		set
		{
			_SetMark |= 17179869184uL;
			GetOrCreatePoco().OptionInteractionType = value;
		}
	}

	public virtual IVisualNovelOptionGroupConfigBase? OptionGroup
	{
		get
		{
			if ((_SetMark & 0x800000000L) != 0L)
			{
				return PocoInterface.OptionGroup;
			}
			if (FbInstance != null)
			{
				return FbInstance.OptionGroup;
			}
			return PocoInterface?.OptionGroup;
		}
		set
		{
			_SetMark |= 34359738368uL;
			GetOrCreatePoco().OptionGroup = value;
		}
	}

	public virtual float? DialogDelay
	{
		get
		{
			if ((_SetMark & 0x1000000000L) != 0L)
			{
				return PocoInterface.DialogDelay;
			}
			if (FbInstance != null)
			{
				return FbInstance.DialogDelay;
			}
			return PocoInterface?.DialogDelay;
		}
		set
		{
			_SetMark |= 68719476736uL;
			GetOrCreatePoco().DialogDelay = value;
		}
	}

	public virtual bool? ClickShowFull
	{
		get
		{
			if ((_SetMark & 0x2000000000L) != 0L)
			{
				return PocoInterface.ClickShowFull;
			}
			if (FbInstance != null)
			{
				return FbInstance.ClickShowFull;
			}
			return PocoInterface?.ClickShowFull;
		}
		set
		{
			_SetMark |= 137438953472uL;
			GetOrCreatePoco().ClickShowFull = value;
		}
	}

	public virtual string? Interjection
	{
		get
		{
			if ((_SetMark & 0x4000000000L) != 0L)
			{
				return PocoInterface.Interjection;
			}
			if (FbInstance != null)
			{
				return FbInstance.Interjection;
			}
			return PocoInterface?.Interjection;
		}
		set
		{
			_SetMark |= 274877906944uL;
			GetOrCreatePoco().Interjection = value;
		}
	}

	public virtual IVisualNovelPortraitTransform? Transform
	{
		get
		{
			if ((_SetMark & 0x8000000000L) != 0L)
			{
				return PocoInterface.Transform;
			}
			if (_TransformInited)
			{
				return _TransformCache;
			}
			_TransformInited = true;
			if (FbInstance != null)
			{
				_TransformCache = IVisualNovelPortraitTransform.Create(FbInstance.Transform);
			}
			else
			{
				_TransformCache = PocoInterface?.Transform;
			}
			return _TransformCache;
		}
		set
		{
			_SetMark |= 549755813888uL;
			GetOrCreatePoco().Transform = value;
			_TransformInited = false;
		}
	}

	public virtual IVisualNovelRoleConfig? RoleConfig
	{
		get
		{
			if ((_SetMark & 0x10000000000L) != 0L)
			{
				return PocoInterface.RoleConfig;
			}
			if (_RoleConfigInited)
			{
				return _RoleConfigCache;
			}
			_RoleConfigInited = true;
			if (FbInstance != null)
			{
				_RoleConfigCache = IVisualNovelRoleConfig.Create(FbInstance.RoleConfig);
			}
			else
			{
				_RoleConfigCache = PocoInterface?.RoleConfig;
			}
			return _RoleConfigCache;
		}
		set
		{
			_SetMark |= 1099511627776uL;
			GetOrCreatePoco().RoleConfig = value;
			_RoleConfigInited = false;
		}
	}

	public virtual IVisualNovelBackgroundBase? VisualNovelBackgroundConfig
	{
		get
		{
			if ((_SetMark & 0x20000000000L) != 0L)
			{
				return PocoInterface.VisualNovelBackgroundConfig;
			}
			if (FbInstance != null)
			{
				return FbInstance.VisualNovelBackgroundConfig;
			}
			return PocoInterface?.VisualNovelBackgroundConfig;
		}
		set
		{
			_SetMark |= 2199023255552uL;
			GetOrCreatePoco().VisualNovelBackgroundConfig = value;
		}
	}

	public virtual IVisualNovelCgBase? CgConfig
	{
		get
		{
			if ((_SetMark & 0x40000000000L) != 0L)
			{
				return PocoInterface.CgConfig;
			}
			if (FbInstance != null)
			{
				return FbInstance.CgConfig;
			}
			return PocoInterface?.CgConfig;
		}
		set
		{
			_SetMark |= 4398046511104uL;
			GetOrCreatePoco().CgConfig = value;
		}
	}

	public virtual IVisualNovelDisplayItemBase? DisplayItemConfig
	{
		get
		{
			if ((_SetMark & 0x80000000000L) != 0L)
			{
				return PocoInterface.DisplayItemConfig;
			}
			if (FbInstance != null)
			{
				return FbInstance.DisplayItemConfig;
			}
			return PocoInterface?.DisplayItemConfig;
		}
		set
		{
			_SetMark |= 8796093022208uL;
			GetOrCreatePoco().DisplayItemConfig = value;
		}
	}

	public virtual int? PlotKeyId
	{
		get
		{
			if ((_SetMark & 0x100000000000L) != 0L)
			{
				return PocoInterface.PlotKeyId;
			}
			if (FbInstance != null)
			{
				return FbInstance.PlotKeyId;
			}
			return PocoInterface?.PlotKeyId;
		}
		set
		{
			_SetMark |= 17592186044416uL;
			GetOrCreatePoco().PlotKeyId = value;
		}
	}

	public virtual List<IVisualNovelPerformanceBase>? StartPerformances
	{
		get
		{
			if ((_SetMark & 0x200000000000L) != 0L)
			{
				return PocoInterface.StartPerformances;
			}
			if (FbInstance != null)
			{
				return FbInstance.StartPerformances;
			}
			return PocoInterface?.StartPerformances;
		}
		set
		{
			_SetMark |= 35184372088832uL;
			GetOrCreatePoco().StartPerformances = value;
		}
	}

	public virtual List<IVisualNovelPerformanceBase>? EndPerformances
	{
		get
		{
			if ((_SetMark & 0x400000000000L) != 0L)
			{
				return PocoInterface.EndPerformances;
			}
			if (FbInstance != null)
			{
				return FbInstance.EndPerformances;
			}
			return PocoInterface?.EndPerformances;
		}
		set
		{
			_SetMark |= 70368744177664uL;
			GetOrCreatePoco().EndPerformances = value;
		}
	}

	private ITalkItemVisualNovelTalk_SetValue GetOrCreatePoco()
	{
		return PocoInterface ?? (PocoInterface = new ITalkItemVisualNovelTalk_SetValue());
	}

	public static ITalkItemVisualNovelTalk Create(Aki.TDConfigMgr.Action.Fb.ITalkItemVisualNovelTalk? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemVisualNovelTalk
		{
			FbInstance = instance
		};
	}

	public static ITalkItemVisualNovelTalk CreateFromSetValue(ITalkItemVisualNovelTalk_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemVisualNovelTalk
		{
			PocoInterface = value
		};
	}

	public new ITalkItemVisualNovelTalk_SetValue ToSetValue()
	{
		return new ITalkItemVisualNovelTalk_SetValue
		{
			Type = Type,
			Id = Id,
			PlotLineId = PlotLineId,
			PlotLineKey = PlotLineKey,
			Name = Name,
			_folded = _Folded,
			_editFlag = _EditFlag,
			WhoId = WhoId,
			TextId = TextId,
			TidTalk = TidTalk,
			WaitTime = WaitTime,
			CaptionParams = CaptionParams,
			Actions = Actions,
			Options = Options,
			OptionHintText = OptionHintText,
			Montage = Montage,
			CameraData = CameraData,
			FlowTemplate = FlowTemplate,
			FlowTemplateList = FlowTemplateList,
			ActorMontageArray = ActorMontageArray,
			ActorFaceExpressionArray = ActorFaceExpressionArray,
			ActorLookAtArray = ActorLookAtArray,
			ActorTurnToArray = ActorTurnToArray,
			TalkAkEvent = TalkAkEvent,
			TalkEndAkEvent = TalkEndAkEvent,
			UniversalTone = UniversalTone,
			BackgroundConfig = BackgroundConfig,
			PlayVoice = PlayVoice,
			TimeLimitOptionGroup = TimeLimitOptionGroup,
			GamepadShake = GamepadShake,
			IntroActions = IntroActions,
			ActorFxEmoteArray = ActorFxEmoteArray,
			TalkEffectArray = TalkEffectArray,
			ActorVisibilityArray = ActorVisibilityArray,
			OptionInteractionType = OptionInteractionType,
			OptionGroup = OptionGroup,
			DialogDelay = DialogDelay,
			ClickShowFull = ClickShowFull,
			Interjection = Interjection,
			Transform = Transform,
			RoleConfig = RoleConfig,
			VisualNovelBackgroundConfig = VisualNovelBackgroundConfig,
			CgConfig = CgConfig,
			DisplayItemConfig = DisplayItemConfig,
			PlotKeyId = PlotKeyId,
			StartPerformances = StartPerformances,
			EndPerformances = EndPerformances
		};
	}
}
