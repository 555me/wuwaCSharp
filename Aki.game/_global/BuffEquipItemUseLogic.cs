using Aki.Config;
using CSharpScript.Game.Module.Inventory;

public class BuffEquipItemUseLogic : ItemUseLogicBase
{
	public override bool IsMatch(int itemId)
	{
		return InventoryConfig.Instance.GetItemConfigData(itemId)?.Parameters.ContainsKey(5) ?? false;
	}

	public override void OnUse(int itemId, int num)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		BuffItemConfig instance = BuffItemConfig.Instance;
		BuffItemModel instance2 = BuffItemModel.Instance;
		if (instance.IsEquipBuffItem(itemId) && !instance2.IsEquippedBuffItem(itemId))
		{
			int buffEquipItemCategory = instance.GetBuffEquipItemCategory(itemId);
			int? equippedBuffItemId = instance2.GetEquippedBuffItemId((EBuffItemEquipCategory)buffEquipItemCategory);
			if (equippedBuffItemId.HasValue)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ReplaceBuffEquipItemConfirm);
				confirmBoxDataNew.FunctionMap.Add(1, () =>
				{
				});
				confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
				ItemInfo value = InventoryConfig.Instance.GetItemConfig(equippedBuffItemId.Value).Value;
				string name = value.Name;
				confirmBoxDataNew.SetTextArgs(ConfigMultiTextLang.GetLocalTextNew(name, (string)null));
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
		}
		InventoryController.Instance.RequestItemUse(itemId, 1);
		void confirmCallback()
		{
			InventoryController.Instance.RequestItemUse(itemId, 1);
		}
	}
}
