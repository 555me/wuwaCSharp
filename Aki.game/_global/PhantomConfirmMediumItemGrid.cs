using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;

public class PhantomConfirmMediumItemGrid : LoopScrollMediumItemGrid<int>
{
	private PhantomBattleData? CurrentData;

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemUid(CurrentData.GetUniqueId(), CurrentData.GetConfigId());
	}

	protected override void OnRefresh(int uniqueId, bool isSelected, int gridIndex)
	{
		InventoryModel instance = InventoryModel.Instance;
		if (PhantomBattleModel.Instance.GetPhantomDataBase(uniqueId) is PhantomBattleData phantomBattleData)
		{
			CurrentData = phantomBattleData;
			PhantomItemData phantomItemData = instance.GetPhantomItemData(uniqueId);
			int quality = phantomBattleData.GetQuality();
			PhantomMediumItemGrid phantomMediumItemGrid = new PhantomMediumItemGrid
			{
				Data = phantomBattleData,
				ItemConfigId = phantomBattleData.GetConfigId(useSkin: true),
				BottomText = "+" + phantomBattleData.GetPhantomLevel(),
				StarLevel = quality,
				QualityId = quality,
				IsLockVisible = phantomItemData.GetIsLock(),
				IsDeprecate = phantomItemData.GetIsDeprecated(),
				IsRedDotVisible = false,
				IsNewVisible = false,
				Level = phantomBattleData.GetCost(),
				IsLevelTextUseChangeColor = true,
				FetterGroupId = phantomBattleData.GetFetterGroupId()
			};
			phantomMediumItemGrid.StackDisplayInfo = new PhantomStackDisplay
			{
				StackCount = phantomItemData.GetStackCount(),
				SelectedCount = 0,
				CanStack = PhantomStackUtil.CanStackWithSameSpec(phantomBattleData)
			};
			if (PhantomBattleController.Instance.CheckIsEquip(uniqueId))
			{
				int? equipRole = PhantomBattleController.Instance.GetEquipRole(uniqueId);
				bool value = PhantomBattleModel.Instance.CheckPhantomIsMain(uniqueId);
				phantomMediumItemGrid.VisionRoleHeadInfo = new VisionRoleHeadInfo
				{
					RoleConfigId = equipRole,
					VisionUniqueId = uniqueId
				};
				phantomMediumItemGrid.IsMainVisionVisible = value;
			}
			Apply(phantomMediumItemGrid);
		}
	}

	public PhantomBattleData? GetCurrentData()
	{
		return CurrentData;
	}
}
