using System;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public class CommonQteSingleClickContext : CommonQteContextBase
{
	public int ResponseCount;

	public int TargetCount = -1;

	public CommonQteSingleClickContext()
	{
		Type = ECommonQteContextType.SingleButtonSingleClick;
	}

	protected override void OnSetConfig(SCommonQte config)
	{
		TargetCount = 1;
	}

	protected override void OnResponse()
	{
		if (!((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null) && (IsPending() || IsPendingSuccess()))
		{
			if (IsPending())
			{
				CommonQteController.Instance.PlayGamepadShake();
				ResponseCount++;
			}
			CheckQteConditionAndDoSuccess();
		}
	}

	protected override void OnUpdateTime(float delta)
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)197, (ELogAuthor)68, "Context中获取不到Config", new ReadOnlySpan<(string, object)>(("QteId", (object)QteId)));
			CommonQteController.Instance.StopCurrentQte();
			return;
		}
		PassTime += delta;
		if (!CheckQteConditionAndDoSuccess() && !IsPermanent && PassTime > Duration)
		{
			QteFail();
		}
	}

	protected override string? OnGetAction(int? index = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		SCommonQteButton uIConfig = Config.BaseConfig.SingleClickConfig.UIConfig;
		return CommonQteContextBase.GetQteActionNameByActionId((uIConfig.ActionId > 0) ? uIConfig.ActionId : TEnumAsByte<ECommonQteInputAction>.op_Implicit(uIConfig.Action), QteId);
	}

	protected override SCommonQte_SingleClick? OnGetUiConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.SingleClickConfig;
	}

	protected override SCommonQteButton? GetUiButtonConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.SingleClickConfig.UIConfig;
	}

	public override bool CheckQteConditionMatch()
	{
		return ResponseCount >= TargetCount;
	}

	public override bool IsAttachToActor()
	{
		return Config?.BaseConfig.SingleClickConfig.IsAttachToActor ?? false;
	}

	public override SCommonQte_Attach? GetAttachConfig()
	{
		return Config?.BaseConfig.SingleClickConfig.AttachConfig;
	}
}
