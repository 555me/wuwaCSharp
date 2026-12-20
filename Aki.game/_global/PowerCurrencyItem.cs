using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

public class PowerCurrencyItem : CommonCurrencyItem, IWorldMapItemVisibleControlInterface
{
	private int CurrentCurrentId;

	private bool OverPowerEventListenerAdded;

	public EWorldMapShowMode ShowMode { get; set; }

	protected override void OnStart()
	{
		base.OnStart();
		AddOverPowerEventListener();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		RemoveOverPowerEventListener();
	}

	public void AddOverPowerEventListener()
	{
		if (!OverPowerEventListenerAdded)
		{
			OverPowerEventListenerAdded = true;
			EventSystem.Instance.Add(EEventName.OnPowerChangedWithId, (Delegate)new Action<int>(OnPowerChangedWithId));
		}
	}

	public void RemoveOverPowerEventListener()
	{
		if (OverPowerEventListenerAdded)
		{
			OverPowerEventListenerAdded = false;
			EventSystem.Instance.Remove(EEventName.OnPowerChangedWithId, (Delegate)new Action<int>(OnPowerChangedWithId));
		}
	}

	public override void RefreshTemp(int itemId, string? countText = null)
	{
		ShowWithoutText(itemId);
	}

	public override void ShowWithoutText(int itemId)
	{
		CurrentCurrentId = itemId;
		base.ShowWithoutText(itemId);
		OnPowerChangedWithId(itemId);
	}

	public override void RefreshCountText(string? text = null)
	{
		if (text != null)
		{
			base.RefreshCountText(text);
		}
		else if (CurrentCurrentId != 0)
		{
			OnPowerChangedWithId(CurrentCurrentId);
		}
	}

	public override void RefreshAddButtonActive()
	{
		SetButtonActive(CurrentCurrentId == 5 && !UiManager.Instance.IsViewOpen(EUiViewName.PowerView));
	}

	private void OnPowerChangedWithId(int itemId)
	{
		if (CurrentCurrentId == itemId)
		{
			PowerData powerDataById = PowerModel.Instance.GetPowerDataById(itemId);
			int currentPower = powerDataById.GetCurrentPower();
			int powerLimit = powerDataById.GetPowerLimit();
			string powerCurrencyShowTextId = powerDataById.GetPowerCurrencyShowTextId();
			SetCountTextNew(powerCurrencyShowTextId, currentPower, powerLimit);
			bool bActive = powerDataById.IfNeedShowMax() && currentPower >= powerLimit;
			RefreshMaxItem(bActive);
		}
	}

	public void SetWorldMapSelfShow(EWorldMapShowMode showMode)
	{
		ShowMode = showMode;
	}

	public void RefreshWorldMapSelfShow(EWorldMapShowMode showMode)
	{
		SetUiActive(showMode == EWorldMapShowMode.Default);
	}
}
