using System;
using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class LongTimeToTriggerComponent : HotKeyComponent
{
	private float CurPressTime;

	private TimerHandle? LongPressRefreshTimerId;

	private bool IsLockActionName;

	public LongTimeToTriggerComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		DeactivateLongPress();
		TryActivateLongPress();
		OnPressAction();
	}

	protected override void OnRelease(HotKeyMap config)
	{
		if (CurPressTime >= (float)(config.LongPressTime + config.ReleaseFailureTime))
		{
			ClickButton(config.BindButtonTag);
		}
		SetLongPressState(0f);
		SetCurComponentAlpha(0f);
		DeactivateLongPress();
		OnReleaseAction();
		IsLockActionName = false;
	}

	protected virtual void ClickButton(string tag)
	{
		if (tag == "tag1")
		{
			UiNavigationNewController.Instance.HotKeyCloseView();
		}
		else
		{
			UiNavigationNewController.Instance.ClickButton(tag);
		}
	}

	protected override void OnUnRegisterMe()
	{
		DeactivateLongPress();
	}

	private void DeactivateLongPress()
	{
		if (LongPressRefreshTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(LongPressRefreshTimerId);
			LongPressRefreshTimerId = null;
		}
		CurPressTime = 0f;
	}

	private void TryActivateLongPress()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		LongPressRefreshTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnLongPressRefreshCallback, 20f, 1f, (Stat)null, (string)null, true);
	}

	private void OnLongPressRefreshCallback(float _)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		CurPressTime += 20f;
		Nullable hotKeyConfig = GetHotKeyConfig();
		if (hotKeyConfig.HasValue)
		{
			float num = 0f;
			float curPressTime = CurPressTime;
			HotKeyMap value = hotKeyConfig.Value;
			if (curPressTime > (float)value.ReleaseFailureTime)
			{
				HandleLockActionName();
				value = hotKeyConfig.Value;
				int longPressTime = value.LongPressTime;
				float curPressTime2 = CurPressTime;
				value = hotKeyConfig.Value;
				num = (curPressTime2 - (float)value.ReleaseFailureTime) / (float)longPressTime;
			}
			if (num >= 1f)
			{
				OnHandleLongPressRefresh(num);
				ReleaseWithoutCheck();
			}
			else
			{
				SetLongPressState(num);
				SetCurComponentAlpha((num > 0f) ? 1 : 0);
			}
		}
	}

	private void SetLongPressState(float percent)
	{
		CurComponent.SetLongPressState(percent);
		OnHandleLongPressRefresh(percent);
	}

	private void SetCurComponentAlpha(float alpha)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable hotKeyConfig = GetHotKeyConfig();
		if (hotKeyConfig.HasValue)
		{
			HotKeyMap value = hotKeyConfig.Value;
			if (value.ApplicableType == 6)
			{
				CurComponent.SetLongPressItemAlpha(alpha);
			}
		}
	}

	private void HandleLockActionName()
	{
		if (IsLockActionName)
		{
			return;
		}
		IsLockActionName = true;
		UiNavigationModel instance = UiNavigationModel.Instance;
		if (instance == null)
		{
			return;
		}
		foreach (HotKeyComponent item in instance.GetActionHotKeyComponentSet(GetActionName()))
		{
			item.ResetPressState();
		}
	}

	protected virtual void OnPressAction()
	{
	}

	protected virtual void OnReleaseAction()
	{
	}

	protected virtual void OnHandleLongPressRefresh(float percent)
	{
	}
}
