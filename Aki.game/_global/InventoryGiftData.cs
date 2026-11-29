using Aki.Config;
using CSharpScript.Game.Ui;

public class InventoryGiftData : UiPopViewData
{
	public int ConfigId;

	public GiftItemData[] ItemList;

	public GiftPackage GiftPackage;

	public int? InitializedSelectedId;

	public int? SelectedCount;

	public InventoryGiftData(int configId, GiftItemData[] itemList, GiftPackage giftPackage, int? initSelectedId, int? selectedCount)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = configId;
		int num = itemList.Length;
		ItemList = new GiftItemData[num];
		for (int i = 0; i < num; i++)
		{
			ItemList[i] = itemList[i];
		}
		GiftPackage = giftPackage;
		InitializedSelectedId = initSelectedId;
		SelectedCount = selectedCount;
	}
}
