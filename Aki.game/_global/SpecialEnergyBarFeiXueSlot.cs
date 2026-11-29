using System;
using CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarFeiXueSlot : SpecialEnergyBarSlot
{
	private bool IsFull;

	public Action<bool>? FullStateChangedCallback;

	protected override void OnStart()
	{
		base.OnStart();
		RefreshFullState(GetKeyEnable(), isStart: true);
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetFullEffectPercent(1f);
		}
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		base.RefreshBarPercent(isStart);
		RefreshFullState(GetKeyEnable());
	}

	private void RefreshFullState(bool isFull, bool isStart = false)
	{
		if (IsFull != isFull || isStart)
		{
			IsFull = isFull;
			if (FullStateChangedCallback != null)
			{
				FullStateChangedCallback(isFull);
			}
		}
	}
}
