using CSharpScript.Game.Module.Item;

public class TipsAbyssDangoData : ItemTipsData
{
	public int DangoId = -1;

	public int SlotIndex = -1;

	public TipsAbyssDangoData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.AbyssDango;
		IsIconByType = true;
		IsQualityByType = true;
		if (data.ExtraParam != null)
		{
			IDangoExtraParam dangoExtraParam = data.ExtraParam as IDangoExtraParam;
			DangoId = dangoExtraParam.DangoId;
			SlotIndex = dangoExtraParam.SlotIndex;
		}
	}
}
