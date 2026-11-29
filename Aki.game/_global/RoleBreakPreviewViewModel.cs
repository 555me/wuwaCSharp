using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi.RoleBreach;
using Cysharp.Threading.Tasks;

public class RoleBreakPreviewViewModel
{
	private RoleBreakPreviewContext? CachedViewContextCore;

	private CostContentItemContext? CachedCostContentItemContextCore;

	private RoleDataBase? CachedRoleInstanceCore;

	private int ChosenLevelCore = -1;

	public RoleDataBase CachedRoleInstance
	{
		get
		{
			return CachedRoleInstanceCore;
		}
		set
		{
			if (CachedRoleInstanceCore == null || value == null)
			{
				CachedRoleInstanceCore = value;
			}
		}
	}

	public int ChosenLevel
	{
		get
		{
			return ChosenLevelCore;
		}
		set
		{
			int maxBreachLevel = CachedRoleInstance.GetLevelData().GetMaxBreachLevel();
			int num = value;
			if (num < 1)
			{
				num = 1;
			}
			else if (num > maxBreachLevel)
			{
				num = maxBreachLevel;
			}
			ChosenLevelCore = num;
			CachedViewContextCore.ChosenLevel = num;
			CachedCostContentItemContextCore.ChosenLevel = num;
		}
	}

	public void Dispose()
	{
		ChosenLevelCore = -1;
		UnbindView();
		UnbindCostContentItem();
	}

	public LevelLayoutGrid CreateLevelLayoutGrid()
	{
		return new LevelLayoutGrid(this);
	}

	private void ExtendToggleClickedCallback(MediumItemGridExtendCallback callbackParam)
	{
		ISelectedData selectedData = callbackParam.Data as ISelectedData;
		ItemController.Instance.OpenItemTipsByItemId(selectedData.ItemId);
		callbackParam.MediumItemGrid.SetSelected(bSelected: true, bForce: true);
	}

	public CostMediumItemGrid CreateItemLayoutGrid()
	{
		CostMediumItemGrid costMediumItemGrid = new CostMediumItemGrid();
		costMediumItemGrid.BindOnExtendToggleClicked(ExtendToggleClickedCallback);
		return costMediumItemGrid;
	}

	public void BindView(RoleBreakPreviewView view)
	{
		CachedViewContextCore = new RoleBreakPreviewContext(this, view);
	}

	public void UnbindView()
	{
		CachedViewContextCore?.Dispose();
		CachedViewContextCore = null;
	}

	public void BindCostContentItem(CostContentItem item)
	{
		CachedCostContentItemContextCore = new CostContentItemContext(this, item);
	}

	public void UnbindCostContentItem()
	{
		CachedCostContentItemContextCore?.Dispose();
		CachedCostContentItemContextCore = null;
	}

	public void HandleViewOnStart()
	{
		int breachLevel = CachedRoleInstance.GetLevelData().GetBreachLevel();
		ChosenLevel = breachLevel + 1;
	}

	public void HandleCostContentItemOnStart()
	{
		RoleLevelData levelData = CachedRoleInstance.GetLevelData();
		CachedCostContentItemContextCore.ChosenLevel = levelData.GetBreachLevel();
	}

	public void HandleViewClosePromise(UniTask<bool> booleanPromise)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(booleanPromise, (Action<bool>)((bool _) =>
		{
			CachedRoleInstance = null;
		})));
	}

	public void HandleItemOnClickToggle(int gridIndex)
	{
		ChosenLevel = gridIndex + 1;
	}

	public void HandleClickLeft()
	{
		ChosenLevel--;
	}

	public void HandleClickRight()
	{
		ChosenLevel++;
	}

	public ILevelLayoutGridData[] BuildLevelLayoutData(int chosenBreakLevel)
	{
		List<ILevelLayoutGridData> list = new List<ILevelLayoutGridData>();
		RoleLevelData levelData = CachedRoleInstance.GetLevelData();
		int breachLevel = levelData.GetBreachLevel();
		for (int i = 0; i < levelData.GetMaxBreachLevel(); i++)
		{
			int num = i + 1;
			list.Add(new LevelLayoutGridData
			{
				IsChosen = (num == chosenBreakLevel),
				IsAvailable = (i < breachLevel),
				LevelContent = num
			});
		}
		return list.ToArray();
	}

	public ISelectedData[]? BuildItemLayoutData(int chosenLevel)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = CachedRoleInstance.GetLevelData();
		bool flag = levelData.GetBreachLevel() >= chosenLevel;
		List<ISelectedData> list = new List<ISelectedData>();
		RoleBreach value = levelData.GetBreachConfig(chosenLevel).Value;
		foreach (KeyValuePair<int, int> item in value.BreachConsume())
		{
			if (item.Key != 2)
			{
				list.Add(new SelectedData
				{
					ItemId = item.Key,
					Count = item.Value,
					IncId = 0,
					SelectedCount = ((!flag) ? InventoryModel.Instance.GetItemCountByConfigId(item.Key) : 0),
					OnlyTextFlag = flag
				});
			}
		}
		return list.ToArray();
	}

	public ICostContentItemData? BuildCostContentItemData(int chosenLevel)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		RoleBreach value = CachedRoleInstance.GetLevelData().GetBreachConfig(chosenLevel).Value;
		Dictionary<int, int> dictionary = value.BreachConsume();
		int costNum = 0;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Key == 2)
			{
				costNum = item.Value;
				break;
			}
		}
		return new CostContentItemData
		{
			CostNum = costNum,
			CostType = EItemId.Gold
		};
	}
}
