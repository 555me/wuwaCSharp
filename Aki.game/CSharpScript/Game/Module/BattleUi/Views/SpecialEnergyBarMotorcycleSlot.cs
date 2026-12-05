namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarMotorcycleSlot : SpecialEnergyBarSlot
{
	public void InitMotorcycleData(EntityHandle? entityHandle, SpecialEnergyBarInfo config, bool needInitKeyItem = true)
	{
		NeedInitKeyItem = needInitKeyItem;
		if (!Destroyed && entityHandle != null)
		{
			Config = config;
			OnInitData();
			PercentMachine.Init(0f);
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetFullEffectPercent(1f);
		}
	}

	public void UpdatePercent(float percent, bool keyEnable, bool isStart)
	{
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SlotItemList[i].UpdatePercent(percent * (float)SlotNum - (float)i, keyEnable);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
