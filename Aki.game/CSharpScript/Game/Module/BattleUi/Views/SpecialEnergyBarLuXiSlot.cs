using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuXiSlot : SpecialEnergyBarSlot
{
	private int ColorState = -1;

	public bool ForbidFullEffect;

	protected override void OnStart()
	{
		if (ColorState >= 0)
		{
			OverrideColor = true;
		}
		base.OnStart();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		if (ForbidFullEffect)
		{
			float curPercent = PercentMachine.GetCurPercent();
			bool keyEnable = GetKeyEnable();
			for (int i = 0; i < SlotItemList.Count; i++)
			{
				SlotItemList[i].UpdatePercent(curPercent * (float)SlotNum - (float)i, fullEffectEnable: false);
			}
			KeyItem?.RefreshKeyEnable(keyEnable, isStart);
		}
		else
		{
			base.RefreshBarPercent(isStart);
		}
	}

	public void SetColorState(int state)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (ColorState == state)
		{
			return;
		}
		ColorState = state;
		if (Config == null)
		{
			return;
		}
		string? obj = ((state == 0) ? Config.EffectColor : Config.OtherEffectColorList[state - 1]);
		string text = Config.PointColorList[state];
		FColor color = FColor.FromHex(obj);
		FColor color2 = color;
		if (!string.IsNullOrEmpty(Config.PointColor))
		{
			color2 = FColor.FromHex(text);
		}
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetBarColor(in color);
			slotItem.SetPointColor(in color2);
		}
	}
}
