using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;

public class ItemTipsData
{
	public int IncId;

	public int ConfigId;

	public string Title;

	public int QualityId;

	public bool CanSkip;

	public bool IsIconByType;

	public bool IsQualityByType;

	public EItemTipsType ItemType;

	public ESkipName PreviewType = ESkipName.NoSkip;

	public bool ShowPreview;

	public readonly Action PreviewFunction;

	public IGetWayItemData[]? GetWayData;

	public string? LimitTimeTxt;

	public Func<int, bool> CanClickLockButton = (int uniqueId) => true;

	public Func<int>? UpdateShowNumCallback;

	public Func<bool>? IsShowNumTextCallback;

	public ItemTipsData(ItemTipsParam data)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(data.ItemId);
		ConfigId = data.ItemId;
		IncId = data.ItemUid;
		CanSkip = data.CanSkip;
		PreviewType = itemConfigData.PreviewType;
		ShowPreview = itemConfigData.ShowPreview;
		Title = itemConfigData.Name;
		QualityId = itemConfigData.QualityId;
		PreviewFunction = () =>
		{
			if (!CanSkip)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SkipTask_Prevent");
			}
			else
			{
				SkipTaskManager.Run(PreviewType, ConfigId);
			}
		};
		List<IGetWayItemData> list = new List<IGetWayItemData>();
		if (itemConfigData.ItemAccess != null && itemConfigData.ItemAccess.Length != 0)
		{
			int[] itemAccess = itemConfigData.ItemAccess;
			foreach (int num2 in itemAccess)
			{
				Nullable configById = GetWayConfig.Instance.GetConfigById(num2);
				if (!configById.HasValue || !SkipInterfaceModel.Instance.CheckAccessPathCondition(num2))
				{
					continue;
				}
				int getWayIdLocal = num2;
				AccessPath value = configById.Value;
				int type = value.Type;
				value = configById.Value;
				string description = value.Description;
				value = configById.Value;
				GetWayItemData item = new GetWayItemData(num2, (EGetWayItemType)type, description, value.SortIndex, () =>
				{
					if (CanSkip)
					{
						SkipTaskManager.RunByConfigId(getWayIdLocal, ConfigId);
					}
					else
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("SkipTask_Prevent");
					}
				});
				list.Add(item);
			}
		}
		GetWayData = list.ToArray();
	}

	public bool CanDeprecate()
	{
		if (IncId <= 0)
		{
			return false;
		}
		return InventoryModel.Instance.GetAttributeItemData(IncId)?.CanDeprecate() ?? false;
	}

	public bool IsShowIconBig()
	{
		return OnIsShowIconBig();
	}

	protected virtual bool OnIsShowIconBig()
	{
		return false;
	}
}
