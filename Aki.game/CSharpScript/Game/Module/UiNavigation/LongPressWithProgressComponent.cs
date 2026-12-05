using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class LongPressWithProgressComponent : HotKeyComponent
{
	private TimerHandle? RefreshTimerId;

	public LongPressWithProgressComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	private void TryActivateRefreshTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (RefreshTimerId == null)
		{
			RefreshTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshCallback, 20f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnRefreshCallback(float deltaTime)
	{
		float num = OnGetProgress();
		if (IsPress)
		{
			if (num >= 1f)
			{
				CurComponent?.SetLongPressState(0f);
				ReleaseWithoutCheck();
				DeactivateRefreshTimer();
				return;
			}
		}
		else if (num <= 0f)
		{
			CurComponent?.SetLongPressState(0f);
			DeactivateRefreshTimer();
			return;
		}
		CurComponent?.SetLongPressState(num);
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.SimulationPointDown(config.BindButtonTag, config.Id);
		TryActivateRefreshTimer();
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.SimulationPointUp(config.BindButtonTag, config.Id);
	}

	private void DeactivateRefreshTimer()
	{
		if (RefreshTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimerId);
			RefreshTimerId = null;
		}
	}

	protected override void OnClear()
	{
		DeactivateRefreshTimer();
	}

	protected virtual float OnGetProgress()
	{
		return 0f;
	}

	protected override bool GetIsLongPress()
	{
		return true;
	}
}
