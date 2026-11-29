using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public class CommonQteContinuousInputContext : CommonQteContextBase
{
	public int ResponseTimes { get; private set; }

	public CommonQteContinuousInputContext()
	{
		Type = ECommonQteContextType.SingleButtonContinuousInput;
	}

	protected override void OnSetConfig(SCommonQte config)
	{
		ResponseTimes = 0;
	}

	protected override void OnResponse()
	{
		if (!((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null) && IsResponsible())
		{
			ResponseTimes++;
			CommonQteController.Instance.PlayGamepadShake();
			CommonQteController.Instance.PlayExtraEffect(HandleId);
			CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventResponse, UiActor);
		}
	}

	protected override void OnResponseEnd()
	{
		CommonQteController.Instance.StopExtraEffect(HandleId);
	}

	protected override void OnUpdateTime(float delta)
	{
		if (!((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null) && (IsPending() || IsPendingSuccess()))
		{
			PassTime += delta;
			CheckQteConditionAndDoSuccess();
		}
	}

	public override bool CheckQteConditionMatch()
	{
		if (!IsPermanent)
		{
			return PassTime >= Duration;
		}
		return false;
	}

	protected override string? OnGetAction(int? index = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SCommonQteButton sCommonQteButton = Config?.BaseConfig.ContinuousInputConfig.UIConfig;
		if ((UnrealScriptStructProxy)(object)sCommonQteButton == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return CommonQteContextBase.GetQteActionNameByActionId((sCommonQteButton.ActionId > 0) ? sCommonQteButton.ActionId : TEnumAsByte<ECommonQteInputAction>.op_Implicit(sCommonQteButton.Action), QteId);
	}

	protected override SCommonQte_ContinuousInput? OnGetUiConfig()
	{
		return Config?.BaseConfig.ContinuousInputConfig;
	}

	protected override SCommonQteButton? GetUiButtonConfig()
	{
		return Config?.BaseConfig.ContinuousInputConfig.UIConfig;
	}

	public override bool IsAttachToActor()
	{
		return Config?.BaseConfig.ContinuousInputConfig.IsAttachToActor ?? false;
	}

	public override SCommonQte_Attach? GetAttachConfig()
	{
		return Config?.BaseConfig.ContinuousInputConfig.AttachConfig;
	}

	public override float GetProgress()
	{
		if (IsPermanent || !(Duration > 0f))
		{
			return 0f;
		}
		return MathUtils.Instance.Clamp(PassTime / Duration, 0f, 1f);
	}
}
