using System;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public class CommonQteSelectOptionContext : CommonQteContextBase
{
	public int ResponseCount;

	public int TargetCount = -1;

	public int SelectOption = -1;

	public int DefaultOption = -1;

	public CommonQteSelectOptionContext()
	{
		Type = ECommonQteContextType.SelectOption;
	}

	protected override void OnSetConfig(SCommonQte config)
	{
		TargetCount = 1;
		DefaultOption = config.BaseConfig.SelectOptionConfig.DefaultOption;
	}

	protected override void OnResponse()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null || (!IsPending() && !IsPendingSuccess()))
		{
			return;
		}
		if (IsPending())
		{
			ResponseCount++;
		}
		if (CheckQteConditionMatch())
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
	}

	protected override void OnQteFail()
	{
		SelectOption = DefaultOption;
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
		if (CheckQteConditionMatch())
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
		else if (!IsPermanent && PassTime > Duration)
		{
			QteFail();
		}
	}

	public override string? GetAction(int? index = null)
	{
		return OnGetAction(index);
	}

	protected override string? OnGetAction(int? index)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		SCommonQteButton sCommonQteButton = Config.BaseConfig.SelectOptionConfig.UIConfigList.Get(index.GetValueOrDefault());
		return CommonQteContextBase.GetQteActionNameByActionId((sCommonQteButton.ActionId > 0) ? sCommonQteButton.ActionId : TEnumAsByte<ECommonQteInputAction>.op_Implicit(sCommonQteButton.Action), QteId);
	}

	protected override SCommonQte_SelectOption? OnGetUiConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.SelectOptionConfig;
	}

	public override bool CheckQteConditionMatch()
	{
		return ResponseCount >= TargetCount;
	}

	public override bool IsAttachToActor()
	{
		return Config?.BaseConfig.SelectOptionConfig.IsAttachToActor ?? false;
	}

	public override SCommonQte_Attach? GetAttachConfig()
	{
		return Config?.BaseConfig.SelectOptionConfig.AttachConfig;
	}

	public override bool VerifyConfig()
	{
		return true;
	}
}
