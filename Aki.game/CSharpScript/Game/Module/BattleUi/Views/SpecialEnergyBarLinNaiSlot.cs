using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLinNaiSlot : SpecialEnergyBarSlot
{
	private enum EChildType
	{
		PnlSlot,
		PnlHotKey,
		SprDesc
	}

	public SpecialEnergyBarLinNai? OwnerLogic;

	public void SwitchPointColor(bool enhanced)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int num = (enhanced ? 1 : 0);
		FColor color = FColor.FromHex((Config != null && num < Config.PointColorList.Length) ? Config.PointColorList[num] : "ffffff");
		SlotItemList[0].SetPointColor(in color);
	}

	public void SwitchKeyItem(SpecialEnergyBarInfo? cfg, bool pureHotkey = false)
	{
		if (cfg != null)
		{
			Config = cfg;
			KeyItem?.SetConfig(cfg);
			KeyItem?.SwitchToKeyInfoList(Config.KeyInfoList);
		}
		if (pureHotkey)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
		else
		{
			UUIItem? item4 = GetItem(0);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			UUIItem? item5 = GetItem(1);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(2);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
		}
	}

	protected override bool GetKeyEnable()
	{
		return OwnerLogic?.Internal_GetKeyEnable() ?? false;
	}

	public void RefreshKeyEnable(bool enable, bool bForce)
	{
		KeyItem?.RefreshKeyEnable(enable, bForce);
	}
}
