using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class LongPressKeyItemBase : KeyItemBase
{
	private float LongPressTime;

	private float PressTime;

	private bool IsPress;

	public void RefreshActionLongPress(string actionName, float longPressTime = 0f)
	{
		if (!(ActionName == actionName))
		{
			LongPressTime = longPressTime;
			RefreshAction(actionName);
			SetLongPressItemVisible(longPressTime > 0f);
			SetLongPressPercent(0f);
		}
	}

	public void ForceShowLongPress()
	{
		LongPressTime = 0f;
		SetLongPressItemVisible(bVisible: true);
		SetLongPressPercent(100f);
	}

	public override void RefreshAxis(string axisName)
	{
		if (!(AxisName == axisName))
		{
			LongPressTime = 0f;
			SetLongPressItemVisible(bVisible: false);
			base.RefreshAxis(axisName);
		}
	}

	protected override void OnBeforeDestroy()
	{
		DeactivateLongPressRefresh();
	}

	protected override void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType)
	{
		if (!IsEnable)
		{
			DeactivateLongPressRefresh();
		}
		else if (actionType == InputDistributeDefine.EActionType.Press)
		{
			ActivateLongPressRefresh();
		}
		else
		{
			DeactivateLongPressRefresh();
		}
	}

	public void Tick(float delta)
	{
		if (!IsPress)
		{
			return;
		}
		if (!IsEnable)
		{
			DeactivateLongPressRefresh();
			return;
		}
		PressTime += delta;
		SetLongPressPercent(PressTime / LongPressTime);
		if (PressTime >= LongPressTime)
		{
			DeactivateLongPressRefresh();
		}
	}

	private void ActivateLongPressRefresh()
	{
		PressTime = 0f;
		SetLongPressPercent(0f);
		IsPress = true;
	}

	private void DeactivateLongPressRefresh()
	{
		PressTime = 0f;
		SetLongPressPercent(0f);
		IsPress = false;
	}

	private void SetLongPressItemVisible(bool bVisible)
	{
		UUIItem? longPressItem = GetLongPressItem();
		if (longPressItem != null)
		{
			longPressItem.SetUIActive(bVisible);
		}
	}

	private void SetLongPressPercent(float percent)
	{
		UUITexture? longPressTexture = GetLongPressTexture();
		if (longPressTexture != null)
		{
			longPressTexture.SetFillAmount(percent);
		}
	}

	protected abstract override UUIText? GetKeyText();

	protected abstract override UUITexture? GetKeyTexture();

	protected abstract UUITexture? GetLongPressTexture();

	protected abstract UUIItem? GetLongPressItem();
}
