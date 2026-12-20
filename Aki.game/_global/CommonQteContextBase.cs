using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public abstract class CommonQteContextBase
{
	public ECommonQteContextType? Type;

	public int HandleId = -1;

	public int QteId;

	public EQteSource? Source;

	public EQteState State;

	public SCommonQte? Config;

	public float Duration;

	public float LeastDuration;

	public float PassTime;

	public bool IsPermanent;

	public TCommonQteCallback? SuccessCallback;

	public TCommonQteCallback? FailCallback;

	public IQteExtraParams? ExtraParams;

	public IQteResource? Resource;

	public AActor? UiActor;

	public int AudioHandle;

	public int GroupHandleId = -1;

	public int QteGroupId;

	public SCommonQteGroup? GroupConfig;

	public CommonQteGroupContext? GroupContext;

	public long CheckSuccessTime;

	public bool IsPending()
	{
		return State == EQteState.Pending;
	}

	public bool IsPendingSuccess()
	{
		return State == EQteState.PendingSuccess;
	}

	public bool IsSuccess()
	{
		return State == EQteState.Success;
	}

	public bool IsFail()
	{
		return State == EQteState.Fail;
	}

	public bool IsInvalid()
	{
		return State == EQteState.Invalid;
	}

	public bool IsActive()
	{
		int qteHandleId = CommonQteModel.Instance.GetQteHandleId();
		if (HandleId != qteHandleId)
		{
			return GroupHandleId == qteHandleId;
		}
		return true;
	}

	public bool IsResponsible()
	{
		if (IsActive())
		{
			return IsPending();
		}
		return false;
	}

	public void Response()
	{
		OnResponse();
	}

	protected virtual void OnResponse()
	{
	}

	public void ResponseEnd()
	{
		OnResponseEnd();
	}

	protected virtual void OnResponseEnd()
	{
	}

	public void QtePendingSuccess()
	{
		if (State != EQteState.PendingSuccess)
		{
			State = EQteState.PendingSuccess;
			OnQtePendingSuccess();
		}
	}

	protected virtual void OnQtePendingSuccess()
	{
	}

	public void QteSuccess()
	{
		if (State != EQteState.Success)
		{
			State = EQteState.Success;
			OnQteSuccess();
			if (SuccessCallback != null)
			{
				SuccessCallback(this);
			}
			SuccessCallback = null;
			if (GroupHandleId == -1)
			{
				CommonQteController.Instance.StopQte(HandleId);
			}
		}
	}

	protected virtual void OnQteSuccess()
	{
	}

	public void SetQteSuccess()
	{
		if (PassTime < LeastDuration)
		{
			QtePendingSuccess();
		}
		else
		{
			QteSuccess();
		}
	}

	public void QteFail()
	{
		if (State != EQteState.Fail)
		{
			State = EQteState.Fail;
			OnQteFail();
			if (FailCallback != null)
			{
				FailCallback(this);
			}
			FailCallback = null;
			if (GroupHandleId == -1)
			{
				CommonQteController.Instance.StopQte(HandleId);
			}
		}
	}

	protected virtual void OnQteFail()
	{
	}

	public void UpdateTime(float delta)
	{
		OnUpdateTime(delta);
	}

	protected virtual void OnUpdateTime(float delta)
	{
	}

	public void Clear()
	{
		if (IsPending())
		{
			State = EQteState.Invalid;
		}
		OnResponseEnd();
		OnClear();
		SuccessCallback = null;
		FailCallback = null;
		Resource = null;
		UiActor = null;
	}

	protected virtual void OnClear()
	{
	}

	public virtual SCommonQte? GetConfig()
	{
		return Config;
	}

	public virtual string? GetAction(int? index = null)
	{
		return OnGetAction(index);
	}

	protected virtual string? OnGetAction(int? index = null)
	{
		return null;
	}

	public void SetConfig(SCommonQte config)
	{
		Config = config;
		if (config.BaseConfig.Duration < 0f)
		{
			IsPermanent = true;
		}
		else
		{
			Duration = config.BaseConfig.Duration * (float)TimeUtil.Instance.InverseMillisecond;
		}
		LeastDuration = config.BaseConfig.LeastDuration * (float)TimeUtil.Instance.InverseMillisecond;
		OnSetConfig(config);
	}

	protected virtual void OnSetConfig(SCommonQte config)
	{
	}

	public void SetGroupConfig(SCommonQteGroup groupConfig)
	{
		GroupConfig = groupConfig;
		if (groupConfig.Duration < 0f)
		{
			IsPermanent = true;
		}
		else
		{
			IsPermanent = false;
			Duration = groupConfig.Duration * (float)TimeUtil.Instance.InverseMillisecond;
		}
		LeastDuration = groupConfig.LeastDuration * (float)TimeUtil.Instance.InverseMillisecond;
		OnSetGroupConfig(groupConfig);
	}

	protected virtual void OnSetGroupConfig(SCommonQteGroup config)
	{
	}

	public object? GetUiConfig()
	{
		return OnGetUiConfig();
	}

	protected virtual object? OnGetUiConfig()
	{
		return null;
	}

	protected virtual SCommonQteButton? GetUiButtonConfig()
	{
		return null;
	}

	public virtual bool VerifyConfig()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		SCommonQteButton uiButtonConfig = GetUiButtonConfig();
		if ((UnrealScriptStructProxy)(object)uiButtonConfig == (UnrealScriptStructProxy)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HandleId", HandleId);
			buffer[1] = ("Id", QteId);
			instance.Error((ELogModule)200, (ELogAuthor)114, "通用Qte触发失败 没有button config", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		int? qteActionTypeByActionId = GetQteActionTypeByActionId((uiButtonConfig.ActionId > 0) ? uiButtonConfig.ActionId : TEnumAsByte<ECommonQteInputAction>.op_Implicit(uiButtonConfig.Action), QteId);
		int num = TEnumAsByte<ECommonQteActionType>.op_Implicit(uiButtonConfig.ActionType);
		if (num != 0 && qteActionTypeByActionId != num)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("HandleId", HandleId);
			buffer2[1] = ("Id", QteId);
			instance2.Error((ELogModule)200, (ELogAuthor)114, "通用Qte触发失败 行为与行为类型不匹配", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		return true;
	}

	public virtual bool ShouldShowMouseCursor()
	{
		SCommonQte_Extra sCommonQte_Extra = Config?.ExtraConfig;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Extra == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		return sCommonQte_Extra.ShowMouseCursor;
	}

	public virtual bool CheckQteConditionAndDoSuccess()
	{
		if (CheckQteConditionMatch())
		{
			if (GroupContext != null)
			{
				CheckSuccessTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
				GroupContext?.CheckQteConditionAndDoSuccess();
			}
			else
			{
				SetQteSuccess();
			}
			return true;
		}
		return false;
	}

	public virtual bool CheckQteConditionMatch()
	{
		return false;
	}

	public bool CheckQteSuccessInTime(float toleranceTime)
	{
		if (CheckSuccessTime == 0L)
		{
			return false;
		}
		return (float)(DateTimeOffset.Now.ToUnixTimeMilliseconds() - CheckSuccessTime) < toleranceTime;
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

	public virtual bool IsAttachToActor()
	{
		return false;
	}

	public virtual SCommonQte_Attach? GetAttachConfig()
	{
		return null;
	}

	public AActor? GetAttachTarget()
	{
		return ExtraParams?.AttachTarget;
	}

	public static string? GetQteActionNameByActionId(int action, int? qteId = null)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigQteInputActionMappingByQteInputActionId.GetConfig(action, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("action", action);
			buffer[1] = ("QteId", qteId);
			instance.Error((ELogModule)200, (ELogAuthor)114, "QTE输入行为映射不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		QteInputActionMapping value = config.Value;
		return value.QteInputActionName;
	}

	public static int? GetQteActionTypeByActionId(int action, int? qteId = null)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigQteInputActionMappingByQteInputActionId.GetConfig(action, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("action", action);
			buffer[1] = ("QteId", qteId);
			instance.Error((ELogModule)200, (ELogAuthor)114, "QTE输入行为映射不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		QteInputActionMapping value = config.Value;
		return value.QteInputActionType;
	}
}
