using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCustomizationContext : QtaContextBase
{
	private SQta? QtaConfig;

	private QtaCustomizationBaseLogic? QtaCzLogic;

	private bool Inited;

	public bool IsInited => Inited;

	public QtaCustomizationBaseLogic? QtaCustomizationLogic
	{
		get
		{
			if (QtaCzLogic == null)
			{
				return null;
			}
			return QtaCzLogic;
		}
	}

	public QtaCustomizationContext()
	{
		Type = EQtaContextType.Customization;
	}

	protected override void OnSetConfig(SQta config)
	{
		QtaConfig = config;
	}

	public override void OnResourceReady()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		SQta qtaConfig = QtaConfig;
		if ((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null)
		{
			QtaLog.Error((QtaContextBase?)this, "Qta定制型：缺少配置", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		if (qtaConfig.BaseConfig.QtaType != TEnumAsByte<EQtaType>.op_Implicit(EQtaType.定制型))
		{
			QtaLog.Error((QtaContextBase?)this, "Qta定制型：传入的类型不正确", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		TSoftObjectPtr<BP_QtaCustomizationBase_C> daConfig = qtaConfig.BaseConfig.CustomizationConfig.DaConfig;
		if (!((FSoftObjectPtr)daConfig).IsValid())
		{
			QtaLog.Error((QtaContextBase?)this, "Qta定制型：缺少DA配置", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		BP_QtaCustomizationBase_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<BP_QtaCustomizationBase_C>(((FSoftObjectPtr)daConfig).ToAssetPathName());
		if (loadedAsset == null)
		{
			QtaLog.Error(this, "Qta定制型：DA未加载或类型不正确", ("", (object)((FSoftObjectPtr)daConfig).ToAssetPathName()));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		if (loadedAsset is BP_QtaCustomization_LimitedHold_C)
		{
			QtaCzLogic = new QtaCustomizationLimitedHoldLogic();
		}
		else if (loadedAsset != null)
		{
			QtaCzLogic = new QtaCustomizationNull();
		}
		if (QtaCzLogic == null)
		{
			QtaLog.Error((QtaContextBase?)this, "Qta定制型：未正确初始化", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		QtaCzLogic.OnSetConfig(this, qtaConfig, loadedAsset);
		QtaCzLogic.OnQtaStart();
		Inited = true;
		QtaLog.Info((QtaContextBase?)this, "Qta定制型：成功初始化", default(ReadOnlySpan<(string, object)>));
	}

	protected override List<string>? OnGetActions()
	{
		return QtaCzLogic?.OnGetActions();
	}

	protected override void OnQtaResponse(bool press)
	{
		QtaCzLogic?.OnQtaResponse(press);
	}

	protected override void OnUpdateTime(float delta)
	{
		QtaCzLogic?.OnUpdateTime(delta);
	}

	public override float GetProgress()
	{
		return QtaCzLogic?.GetProgress() ?? 0f;
	}

	protected override bool CheckQtaCanEnd()
	{
		return QtaCzLogic?.CheckQtaCanEnd() ?? false;
	}

	public override void OnPreEndQta()
	{
		QtaCzLogic?.OnPreEndQta();
	}

	protected override void OnQtaResult(EQtaResult qtaResult)
	{
		QtaCzLogic?.OnQtaEnd(qtaResult == EQtaResult.Success);
	}
}
