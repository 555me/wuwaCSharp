using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

public class ConsumeMediumItemGrid : LoopScrollMediumItemGrid<TCommonMultipleConsumeData>
{
	protected override void OnRefresh(TCommonMultipleConsumeData data, bool isSelected, int gridIndex)
	{
		InventoryConfig instance = InventoryConfig.Instance;
		int itemId = data.ItemData.ItemId;
		int? num = data.ItemData.IncId;
		int count = data.Count;
		if (itemId == 0)
		{
			EmptyItemGrid parameters = new EmptyItemGrid();
			Apply(parameters);
			return;
		}
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return;
		}
		switch (instance.GetItemDataTypeByConfigId(itemId))
		{
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(num.Value);
			PropMediumItemGrid propMediumItemGrid3 = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = phantomBattleData.GetConfigId(useSkin: true),
				QualityId = phantomBattleData.GetQuality(),
				BottomTextId = itemConfigData.Name,
				StarLevel = itemConfigData.QualityId,
				Level = phantomBattleData.GetCost(),
				IsLevelTextUseChangeColor = true,
				ReduceButtonInfo = new LongPressButton
				{
					IsVisible = true,
					LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
				}
			};
			propMediumItemGrid3.BottomTextId = "VisionLevel";
			propMediumItemGrid3.BottomTextParameter = new object[1] { phantomBattleData.GetPhantomLevel() };
			propMediumItemGrid3.VisionFetterGroupId = phantomBattleData.GetFetterGroupId();
			Apply(propMediumItemGrid3);
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(num.Value);
			PropMediumItemGrid propMediumItemGrid2 = new PropMediumItemGrid();
			propMediumItemGrid2.Data = data;
			propMediumItemGrid2.ItemConfigId = itemId;
			propMediumItemGrid2.BottomTextId = "Text_LevelShow_Text";
			propMediumItemGrid2.BottomTextParameter = new object[1] { weaponDataByIncId.GetLevel() };
			propMediumItemGrid2.StarLevel = itemConfigData.QualityId;
			propMediumItemGrid2.Level = weaponDataByIncId.GetResonanceLevel();
			propMediumItemGrid2.ReduceButtonInfo = new LongPressButton
			{
				IsVisible = true,
				LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
			};
			PropMediumItemGrid parameters2 = propMediumItemGrid2;
			Apply(parameters2);
			break;
		}
		default:
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = itemId,
				StarLevel = itemConfigData.QualityId,
				ReduceButtonInfo = new LongPressButton
				{
					IsVisible = true,
					LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
				}
			};
			if (num.HasValue && num.Value > 0)
			{
				propMediumItemGrid.BottomTextId = itemConfigData.Name;
			}
			else
			{
				propMediumItemGrid.BottomText = count.ToString();
			}
			Apply(propMediumItemGrid);
			break;
		}
		}
	}
}
