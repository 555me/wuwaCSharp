using System;
using Aki.Config;
using CSharpScript.Game.Module.Item;

public class RoleDevDetailSubItemList : LoopScrollSmallItemGrid<IMaterialItemData>
{
	private IMaterialItemData? CurrentData;

	protected override void OnStart()
	{
	}

	protected override void OnRefresh(IMaterialItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		SetSelected(isSelected);
		RefreshMaterialItem(data);
	}

	public override void Refresh(IMaterialItemData data, bool isSelected, int gridIndex)
	{
		OnRefresh(data, isSelected: false, 0);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	private void RefreshMaterialItem(IMaterialItemData data)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		SetSelectVisible(bVisible: false);
		SetExtendToggleEnable(bEnable: false);
		Nullable roleDevStaticConfig = RoleDevConfig.Instance.GetRoleDevStaticConfig();
		int itemId = data.ItemId;
		int? num;
		RoleDevCulProjectConfig valueOrDefault;
		if (!roleDevStaticConfig.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
			num = valueOrDefault.UnknownItemId;
		}
		if (itemId == num)
		{
			object obj;
			if (!roleDevStaticConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
				obj = valueOrDefault.UnknownItemIcon;
			}
			if (obj == null)
			{
				obj = "";
			}
			SetIconByPath((string)obj);
			SetToggleInteractive(state: false);
			SetBottomTextVisible(bVisible: false);
			SetQuality();
		}
		else
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(data.ItemId);
			string bottomText = StringUtils.Format((itemCountByConfigId >= data.RequiredCount) ? "<color=#f7eba6>{0}</color>/{1}" : "<color=#f55e66>{0}</color>/{1}", new string[2]
			{
				itemCountByConfigId.ToString(),
				data.RequiredCount.ToString()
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
	}

	public static IMaterialItemData CreateMaterialData(int itemId, int requiredCount)
	{
		return new MaterialItemData
		{
			ItemId = itemId,
			RequiredCount = requiredCount
		};
	}

	protected override void OnExtendToggleClicked()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		IMaterialItemData currentData = CurrentData;
		if (currentData != null)
		{
			int itemId = currentData.ItemId;
			Nullable roleDevStaticConfig = RoleDevConfig.Instance.GetRoleDevStaticConfig();
			int? num;
			if (!roleDevStaticConfig.HasValue)
			{
				num = null;
			}
			else
			{
				RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
				num = valueOrDefault.UnknownItemId;
			}
			if (itemId != num)
			{
				ItemController.Instance.OpenItemTipsByItemId(currentData.ItemId);
			}
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}
}
