using System;
using Aki.Config;
using CSharpScript.Game.Module.Item;

public class EquipBuffItemDetailViewData
{
	public RoleSkinData? RoleSkinData;

	public string PreviewTitle = "";

	public string Description = "";

	public string TitleName = "";

	public void LoadFromItemId(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ItemConfig.Instance.GetConfig(itemId);
		if (config.HasValue)
		{
			ItemInfo value = config.Value;
			TitleName = value.Name;
			value = config.Value;
			Description = value.BgDescription;
		}
	}
}
