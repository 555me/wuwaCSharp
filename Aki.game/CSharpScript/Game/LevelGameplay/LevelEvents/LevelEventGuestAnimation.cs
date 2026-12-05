using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventGuestAnimation : LevelEventBase
{
	public LevelEventGuestAnimation(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		GuestOperateUiAnimation val = (GuestOperateUiAnimation)(object)((inParams is GuestOperateUiAnimation) ? inParams : null);
		EGuestOperateUiAnimation type = val.UiAnimationConfig.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IGuestOperateUiAnimationType uiAnimationConfig = val.UiAnimationConfig;
				StopUiEffect((IStopGuestUiAnimation)(object)((uiAnimationConfig is IStopGuestUiAnimation) ? uiAnimationConfig : null));
			}
		}
		else
		{
			IGuestOperateUiAnimationType uiAnimationConfig2 = val.UiAnimationConfig;
			PlayUiEffect((IPlayGuestUiAnimation)(object)((uiAnimationConfig2 is IPlayGuestUiAnimation) ? uiAnimationConfig2 : null));
		}
	}

	private void PlayUiEffect(IPlayGuestUiAnimation config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((IPlayGuestUiAnimationType)config.PlayGuestUiAnimation).Type == 0)
		{
			BattleUiModel.Instance.GuestEffect = true;
			EventSystem.Instance.Emit(EEventName.ShowGuestEffect, p1: true);
		}
	}

	private void StopUiEffect(IStopGuestUiAnimation config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((IStopGuestUiAnimationType)config.StopGuestUiAnimation).Type == 0)
		{
			BattleUiModel.Instance.GuestEffect = false;
			EventSystem.Instance.Emit(EEventName.ShowGuestEffect, p1: false);
		}
	}
}
