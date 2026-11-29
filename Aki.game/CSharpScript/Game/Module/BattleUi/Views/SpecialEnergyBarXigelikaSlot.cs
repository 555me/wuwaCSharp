namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXigelikaSlot : SpecialEnergyBarSlot
{
	private readonly bool[] SegmentVisibles = new bool[4] { true, true, true, true };

	public void SwitchKeyItem(SpecialEnergyBarInfo cfg)
	{
		if (cfg != null)
		{
			Config = cfg;
			KeyItem?.SetConfig(cfg);
			KeyItem?.SwitchToKeyInfoList(Config.KeyInfoList);
			ClearAllTagCountChangedCallback();
			InitKeyEnableTag();
			KeyItem?.RefreshKeyEnable(GetKeyEnable(), bForce: false);
		}
	}

	public void SetSegmentVisible(int i, bool visible)
	{
		if (0 <= i && i < SegmentVisibles.Length && SegmentVisibles[i] != visible)
		{
			SegmentVisibles[i] = visible;
			SlotItemList[i].SetUiActive(visible);
		}
	}
}
