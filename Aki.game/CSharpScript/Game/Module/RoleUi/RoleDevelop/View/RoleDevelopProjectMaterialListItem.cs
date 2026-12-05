using Aki.Config;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectMaterialListItem : LoopScrollSmallItemGrid<RoleDevelopNeedItem>
{
	protected override void OnRefresh(RoleDevelopNeedItem data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevelopUtil.IsUnknownItem(data.ItemId))
		{
			RoleDevCulProjectConfig value = RoleDevConfig.Instance.GetRoleDevStaticConfig().Value;
			SetIconByPath(value.UnknownItemIcon ?? "");
			SetToggleInteractive(state: false);
			SetBottomTextVisible(bVisible: false);
			SetQuality();
			return;
		}
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(data.ItemId);
		string bottomText = StringUtils.Format((itemCountByConfigId >= data.Count) ? "<color=#f7eba6>{0}</color>/{1}" : "<color=#f55e66>{0}</color>/{1}", new string[2]
		{
			itemCountByConfigId.ToString(),
			data.Count.ToString()
		});
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			ItemConfigId = data.ItemId,
			BottomText = bottomText,
			Data = data
		};
		Apply(parameters);
		SetToggleInteractive(state: true);
	}

	protected override void OnExtendToggleClicked()
	{
		if (Data is RoleDevelopNeedItem roleDevelopNeedItem)
		{
			ItemController.Instance.OpenItemTipsByItemId(roleDevelopNeedItem.ItemId);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}
}
