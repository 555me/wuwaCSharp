using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.QuickTimeAction.Condition;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaContextBase : IQtaContext, IUiProhibitRefreshData
{
	public EQtaContextType? Type;

	public int QtaPriority;

	public SQta? Config;

	protected EQtaState StateInner;

	protected EQtaResult ResultTypeInner;

	public IQtaExtraParams? ExtraParams;

	public TQtaCallback? ResultCallback;

	public EQtaSource? Source;

	public float Duration;

	public float LeastDuration;

	public float PassTime;

	public bool IsPermanent;

	private bool IsPendingExternalCompletion;

	public Dictionary<int, IQtaPromptResource>? Resource;

	public AActor? UiActor;

	public EUiViewName? QtaViewName;

	private bool NeedStopWhenFightInputBlocked;

	private bool IsStoppingByFightInputBlocked;

	private LazyConditionQta? LazyCondition;

	private List<int> AppliedTagIds = new List<int>();

	private string[] InputDistributeFilterTags = Array.Empty<string>();

	public int HandleId { get; set; } = -1;

	public int QtaId { get; set; }

	public EQtaState State => StateInner;

	public EQtaResult ResultType
	{
		get
		{
			if (!IsEnd())
			{
				return EQtaResult.None;
			}
			return ResultTypeInner;
		}
	}

	public EQtaResult PendingResultType => ResultTypeInner;

	public bool IsInvalid()
	{
		return StateInner == EQtaState.Invalid;
	}

	public bool IsPending()
	{
		return StateInner == EQtaState.Pending;
	}

	public bool IsPendingSuccess()
	{
		return StateInner == EQtaState.PendingSuccess;
	}

	public bool IsEnd()
	{
		return StateInner == EQtaState.Ended;
	}

	public bool HasResult()
	{
		return ResultTypeInner != EQtaResult.None;
	}

	public bool IsSuccess()
	{
		if (IsEnd())
		{
			return ResultTypeInner == EQtaResult.Success;
		}
		return false;
	}

	public bool IsFail()
	{
		if (IsEnd())
		{
			return ResultTypeInner != EQtaResult.Success;
		}
		return false;
	}

	public bool IsActive()
	{
		int qtaHandleId = QtaModel.Instance.GetQtaHandleId();
		return HandleId == qtaHandleId;
	}

	public void SetConfig(SQta config)
	{
		Config = config;
		QtaPriority = config.Priority;
		if (config.BaseConfig.Duration < 0f)
		{
			IsPermanent = true;
		}
		else
		{
			Duration = config.BaseConfig.Duration * (float)TimeUtil.Instance.InverseMillisecond;
		}
		LeastDuration = config.BaseConfig.LeastDuration * (float)TimeUtil.Instance.InverseMillisecond;
		if (config.DeactiveCondition.Contents.Num() > 0)
		{
			LazyCondition = new LazyConditionQta(OnConditionResultCallback);
			LazyCondition.SetParamWithEntity((Entity?)(object)ExtraParams?.EntityHandle?.Entity);
			LazyCondition.SetQtaCondition(config.DeactiveCondition, config, 1, immediatelyCheck: false);
		}
		ApplyTagsToEntity(add: true);
		SetUiProhibitRefresh(reg: true);
		InputDistributeController.Instance.RefreshInputTag();
		OnSetConfig(config);
		NeedStopWhenFightInputBlocked = config.StopWhenFightInputBlocked;
		if (NeedStopWhenFightInputBlocked)
		{
			EventSystem.Instance.Add<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
		}
	}

	private void OnConditionResultCallback(bool met, int payloadId)
	{
		if (!IsEnd() && met && payloadId == 1)
		{
			SetQtaResult(EQtaResult.DeactiveConditionMet);
		}
	}

	private void ApplyTagsToEntity(bool add)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		IQtaExtraParams? extraParams = ExtraParams;
		object obj;
		if (extraParams == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entityHandle = extraParams.EntityHandle;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			}
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null)
		{
			return;
		}
		if (AppliedTagIds.Count > 0)
		{
			for (int num = AppliedTagIds.Count - 1; num >= 0; num--)
			{
				baseTagComponent.RemoveTag(AppliedTagIds[num]);
			}
			AppliedTagIds.Clear();
		}
		if (!add || (UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return;
		}
		TArray<FGameplayTag> gameplayTags = Config.BaseConfig.ActiveTags.GameplayTags;
		if (gameplayTags.Num() > 0)
		{
			for (int i = 0; i < gameplayTags.Num(); i++)
			{
				FGameplayTag val = gameplayTags.Get(i);
				AppliedTagIds.Add(GameplayTagExtensions.TagId(val));
				baseTagComponent.AddTag(GameplayTagExtensions.TagId(val));
			}
		}
	}

	protected virtual void OnSetConfig(SQta config)
	{
	}

	public virtual void OnResourceReady()
	{
	}

	public virtual void OnQtaReady()
	{
		LazyCondition?.ForceCheckOnce();
		if (!IsEnd() && NeedStopWhenFightInputBlocked && HasOtherNotAllowFightInputView())
		{
			SetQtaFailWhenFightInputBlocked();
		}
	}

	public SQta? GetConfig()
	{
		return Config;
	}

	public bool IsNoUi()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SQtaBase sQtaBase = Config?.BaseConfig;
		if ((UnrealScriptStructProxy)(object)sQtaBase != (UnrealScriptStructProxy)null && sQtaBase.QtaType == TEnumAsByte<EQtaType>.op_Implicit(EQtaType.定制型) && sQtaBase.CustomizationConfig.ViewType == TEnumAsByte<EQtaCustomizationViewType>.op_Implicit(EQtaCustomizationViewType.无界面))
		{
			return true;
		}
		return false;
	}

	public bool IsQtaView()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		SQtaBase sQtaBase = Config?.BaseConfig;
		if ((UnrealScriptStructProxy)(object)sQtaBase != (UnrealScriptStructProxy)null && sQtaBase.QtaType == TEnumAsByte<EQtaType>.op_Implicit(EQtaType.定制型) && (sQtaBase.CustomizationConfig.ViewType == TEnumAsByte<EQtaCustomizationViewType>.op_Implicit(EQtaCustomizationViewType.拍照并收集物品) || sQtaBase.CustomizationConfig.ViewType == TEnumAsByte<EQtaCustomizationViewType>.op_Implicit(EQtaCustomizationViewType.打开指定界面)))
		{
			return true;
		}
		return false;
	}

	public List<string>? GetActions()
	{
		return OnGetActions();
	}

	protected virtual List<string>? OnGetActions()
	{
		return null;
	}

	public IQtaPromptResource? GetPromptResource(EQtaPromptType promptType)
	{
		return QtaModel.Instance.GetQtaPromptResource(QtaId, promptType);
	}

	public TArray<SBattleQteAction>? GetResultActions(EQtaResult resultType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		for (int i = 0; i < Config.ResultAction.Num(); i++)
		{
			SQtaResultAction sQtaResultAction = Config.ResultAction.Get(i);
			if ((EQtaResult)TEnumAsByte<EQtaResultType>.op_Implicit(sQtaResultAction.ResultType) == resultType)
			{
				return sQtaResultAction.Actions;
			}
		}
		return null;
	}

	public virtual void UpdateTime(float delta)
	{
		if (StateInner == EQtaState.PendingSuccess)
		{
			if (PassTime > LeastDuration)
			{
				SetQtaResult(EQtaResult.Success);
			}
		}
		else
		{
			OnUpdateTime(delta);
		}
	}

	protected virtual void OnUpdateTime(float delta)
	{
	}

	public void QtaResponse(bool press)
	{
		OnQtaResponse(press);
	}

	protected virtual void OnQtaResponse(bool press)
	{
	}

	public void SetQtaResult(EQtaResult qtaResult)
	{
		if (IsEnd())
		{
			return;
		}
		if (IsStoppingByFightInputBlocked)
		{
			StateInner = EQtaState.Ended;
			ResultTypeInner = qtaResult;
		}
		else
		{
			if (IsPendingExternalCompletion)
			{
				if (StateInner != EQtaState.PendingEnd)
				{
					StateInner = EQtaState.PendingEnd;
					ResultTypeInner = qtaResult;
				}
				return;
			}
			if (qtaResult == EQtaResult.Success && PassTime < LeastDuration)
			{
				StateInner = EQtaState.PendingSuccess;
				ResultTypeInner = qtaResult;
				OnQtaPendingSuccess();
				return;
			}
		}
		StateInner = EQtaState.Ended;
		ResultTypeInner = qtaResult;
		OnQtaResult(qtaResult);
		ResultCallback?.Invoke(this, qtaResult);
		ResultCallback = null;
		QtaController.Instance.StopQta(HandleId);
	}

	public void ForceEnd()
	{
		StateInner = EQtaState.Ended;
		ResultTypeInner = EQtaResult.Fail;
	}

	protected virtual void OnQtaPendingSuccess()
	{
	}

	protected virtual void OnQtaResult(EQtaResult qtaResult)
	{
	}

	protected virtual bool CheckQtaCanEnd()
	{
		return false;
	}

	public void EnableExternalConditionMet(EQtaExternalReason reason)
	{
		QtaLog.Info(this, "启用等待外部条件达成", ("reason", (object)reason));
		IsPendingExternalCompletion = true;
	}

	public void OnExternalConditionMet(EQtaExternalReason reason)
	{
		QtaLog.Info(this, "外部条件已达成", ("reason", (object)reason));
		IsPendingExternalCompletion = false;
		if (PendingResultType != EQtaResult.None)
		{
			SetQtaResult(PendingResultType);
		}
	}

	public virtual void OnPreEndQta()
	{
	}

	public float GetRemainingTime()
	{
		return Math.Max(0f, Duration - PassTime);
	}

	public float GetRemainingTimeProgress()
	{
		if (Duration <= 0f)
		{
			return 1f;
		}
		return GetRemainingTime() / Duration;
	}

	public virtual float GetProgress()
	{
		return 0f;
	}

	private void SetUiProhibitRefresh(bool reg)
	{
		SQta? config = Config;
		if (config != null && !config.BaseConfig.EnableInputDistributeFilter)
		{
			return;
		}
		if (InputDistributeFilterTags.Length == 0)
		{
			List<string> list = new List<string>();
			SQtaInputDistribute inputDistributeFilterConfig = Config.BaseConfig.InputDistributeFilterConfig;
			if (inputDistributeFilterConfig.FightInputRoot)
			{
				list.Add("FightInputRoot");
			}
			if (inputDistributeFilterConfig.FightActionInput)
			{
				list.Add("FightInputRoot.FightInput.ActionInput");
			}
			if (inputDistributeFilterConfig.FightAxisInput)
			{
				list.Add("FightInputRoot.FightInput.AxisInput");
			}
			if (inputDistributeFilterConfig.InteractionRoot)
			{
				list.Add("InteractionRoot");
			}
			if (inputDistributeFilterConfig.UiInputRoot)
			{
				list.Add("UiInputRoot");
			}
			InputDistributeFilterTags = list.ToArray();
		}
		if (reg)
		{
			UiProhibitFightInputCenter.Instance.RegisterExtraRefreshData(EUiViewName.QtaView, this);
		}
		else
		{
			UiProhibitFightInputCenter.Instance.UnRegisterExtraRefreshData(EUiViewName.QtaView);
		}
	}

	public bool CheckCondition()
	{
		return true;
	}

	public string[] GetDistributeTags()
	{
		return InputDistributeFilterTags;
	}

	public void Clear()
	{
		if (EventSystem.Instance.Has<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged))
		{
			EventSystem.Instance.Remove<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
		}
		SetUiProhibitRefresh(reg: false);
		InputDistributeController.Instance.RefreshInputTag();
		if (IsPending())
		{
			StateInner = EQtaState.Invalid;
		}
		ApplyTagsToEntity(add: false);
		LazyCondition?.Clear();
		ResultCallback = null;
		Resource = null;
		UiActor = null;
		InputDistributeFilterTags = Array.Empty<string>();
		OnClear();
	}

	protected virtual void OnClear()
	{
	}

	private void OnInputDistributeTagChanged(IReadOnlyList<InputDistributeTag> inputDistributeTags)
	{
		if (HasOtherNotAllowFightInputView())
		{
			SetQtaFailWhenFightInputBlocked();
		}
	}

	private bool HasOtherNotAllowFightInputView()
	{
		HashSet<EUiViewName> notAllowFightInputViewNameSet = InputDistributeModel.Instance.GetNotAllowFightInputViewNameSet();
		if (notAllowFightInputViewNameSet.Contains(EUiViewName.QtaView))
		{
			if (notAllowFightInputViewNameSet.Count > 1)
			{
				return true;
			}
		}
		else if (notAllowFightInputViewNameSet.Count > 0)
		{
			return true;
		}
		return false;
	}

	private void SetQtaFailWhenFightInputBlocked()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		if (IsStoppingByFightInputBlocked)
		{
			return;
		}
		IsStoppingByFightInputBlocked = true;
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			if (IsActive())
			{
				SetQtaResult(EQtaResult.Fail);
			}
		}), (Stat)null, (string)null);
	}
}
