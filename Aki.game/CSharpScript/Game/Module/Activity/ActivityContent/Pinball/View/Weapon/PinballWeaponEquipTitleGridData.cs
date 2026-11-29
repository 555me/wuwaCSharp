namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponEquipTitleGridData : IMultiTemplateGridData<IPinballWeaponEquipTitleItemData, PinballWeaponEquipTitleItem>, IMultiTemplateGridData
{
	public IPinballWeaponEquipTitleItemData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public PinballWeaponEquipTitleGridData(IPinballWeaponEquipTitleItemData data)
	{
		Data = data;
	}

	public int GetTemplateIndex()
	{
		return 0;
	}

	public PinballWeaponEquipTitleItem CreateProxy()
	{
		return new PinballWeaponEquipTitleItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
