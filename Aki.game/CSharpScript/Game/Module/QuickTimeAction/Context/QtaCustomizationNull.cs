using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCustomizationNull : QtaCustomizationBaseLogic
{
	private readonly List<string> Actions = new List<string>();

	private TimerHandle? TimeoutHandle;

	private bool HasBindAction;

	public override void OnSetConfig(QtaCustomizationContext qtaContext, SQta qtaConfig, BP_QtaCustomizationBase_C daConfig)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null || daConfig == null)
		{
			QtaLog.Error((QtaContextBase?)qtaContext, "占位用Qta初始化：缺少配置", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		if (daConfig == null)
		{
			QtaLog.Error((QtaContextBase?)qtaContext, "占位用Qta初始化：配置的DA类型不正确", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		QtaConfig = qtaConfig;
		QtaContext = qtaContext;
		Actions.Clear();
		for (int i = 0; i < qtaConfig.BaseConfig.InputConfig.Num(); i++)
		{
			Nullable val = qtaConfig.BaseConfig.InputConfig.Get(i)?.Action;
			int index = (val.HasValue ? TEnumAsByte<ECommonQteInputAction>.op_Implicit(val.GetValueOrDefault()) : 0);
			if (QtaActionNames.Has(index))
			{
				Actions.Add(QtaActionNames.Get(index));
			}
		}
	}

	public override void OnQtaStart()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		BindAction();
		if (QtaConfig.BaseConfig.Duration > 0f)
		{
			TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				QtaContext?.SetQtaResult(EQtaResult.Timeout);
			}), QtaConfig.BaseConfig.Duration * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, QtaConfig.BaseConfig.TimeDilation);
		}
	}

	private void BindAction()
	{
		if (HasBindAction)
		{
			return;
		}
		HasBindAction = true;
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		foreach (string action in Actions)
		{
			InputDistributeController.Instance.BindActionIgnoreLimit(action, OnInputCallback);
		}
	}

	private void UnbindAction()
	{
		if (!HasBindAction)
		{
			return;
		}
		HasBindAction = false;
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		foreach (string action in Actions)
		{
			InputDistributeController.Instance.UnBindActionIgnoreLimit(action, OnInputCallback);
		}
	}

	private void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _)
	{
		if (QtaContext != null && QtaContext.IsActive() && QtaContext.IsPending())
		{
			QtaContext.QtaResponse(actionType == InputDistributeDefine.EActionType.Press);
		}
	}

	public override List<string>? OnGetActions()
	{
		return Actions;
	}

	public override void OnQtaResponse(bool press = true)
	{
		if (press)
		{
			OnResponseStart();
		}
		else
		{
			OnResponseEnd();
		}
	}

	private void OnResponseStart()
	{
		if (!((UnrealScriptStructProxy)(object)QtaConfig == (UnrealScriptStructProxy)null) && QtaContext != null && (QtaContext.IsPending() || QtaContext.IsPendingSuccess()))
		{
			if (QtaContext.IsPending())
			{
				QtaController.Instance.PlayEffect(EQtaPromptType.按下提示, QtaContext.HandleId);
			}
			CheckCanEnd();
		}
	}

	private void OnResponseEnd()
	{
		if (QtaContext != null)
		{
			QtaController.Instance.PlayEffect(EQtaPromptType.抬起提示, QtaContext.HandleId);
			CheckCanEnd();
		}
	}

	public override void OnUpdateTime(float delta)
	{
		if (QtaContext == null)
		{
			QtaController.Instance.StopCurrentQta();
			return;
		}
		PassTime += delta;
		if (!CheckCanEnd() && !QtaContext.IsPermanent && PassTime > QtaContext.Duration)
		{
			QtaContext.SetQtaResult(EQtaResult.Timeout);
		}
	}

	public override float GetProgress()
	{
		return 0f;
	}

	private bool CheckCanEnd()
	{
		if (QtaContext.State != EQtaState.Pending)
		{
			return true;
		}
		if (CheckCanEndInner())
		{
			QtaContext.SetQtaResult(CheckIsValid() ? EQtaResult.Success : EQtaResult.Fail);
			return true;
		}
		return false;
	}

	protected override bool CheckIsValid()
	{
		return false;
	}

	public override void OnPreEndQta()
	{
		if (QtaContext != null && !QtaContext.IsEnd())
		{
			if (QtaContext.HasResult())
			{
				QtaContext.SetQtaResult(QtaContext.PendingResultType);
			}
			else
			{
				QtaContext.SetQtaResult(EQtaResult.Success);
			}
		}
	}

	private bool CheckCanEndInner()
	{
		return false;
	}

	public override void OnQtaEnd(bool success = false)
	{
		if (TimeoutHandle != null)
		{
			TimerSystem.Instance.Remove(TimeoutHandle);
			TimeoutHandle = null;
		}
		UnbindAction();
	}
}
