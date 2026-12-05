using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuhesSlot : SpecialEnergyBarSlot
{
	private bool IsAdvance;

	public void SwitchKeyItem(SpecialEnergyBarInfo? cfg)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (cfg != null)
		{
			Config = cfg;
			KeyItem?.SetConfig(cfg);
			AttributeId = (EAttributeType)cfg.AttributeId;
			MaxAttributeId = (EAttributeType)cfg.MaxAttributeId;
			RemoveEvents();
			AddEvents();
			OnAttributeChanged();
			ClearAllTagCountChangedCallback();
			InitKeyEnableTag();
			KeyItem?.SwitchToKeyInfoList(cfg.KeyInfoList);
			KeyItem?.RefreshKeyEnable(GetKeyEnable(), bForce: false);
		}
	}

	public void SetBarState(bool isAdvance = false)
	{
		IsAdvance = isAdvance;
		RefreshBarPercent();
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SlotItemList[i].UpdatePercent(curPercent * (float)SlotNum - (float)i, IsAdvance);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
