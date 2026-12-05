using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Manufacture.Compose.Item;

public class ComposeMediumItemGrid : LoopScrollMediumItemGrid<IBaseItemData>
{
	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnRefresh(IBaseItemData data, bool isSelected, int gridIndex)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		int configId = data.ConfigId;
		bool flag = data.IsUnlock > 0;
		int num = 0;
		bool flag2 = true;
		SynthesisFormula valueOrDefault;
		switch (data.MainType)
		{
		case EComposeListType.ReagentProduction:
		{
			Nullable synthesisFormulaById4 = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int num5;
			if (!synthesisFormulaById4.HasValue)
			{
				num5 = 0;
			}
			else
			{
				valueOrDefault = synthesisFormulaById4.GetValueOrDefault();
				num5 = valueOrDefault.ItemId;
			}
			num = num5;
			flag2 = ((IReagentProductionData)data).SubType == ESubComposeDataType.ComposeMenu || ComposeController.Instance.CheckCanReagentProduction(configId);
			break;
		}
		case EComposeListType.Structure:
		{
			Nullable synthesisFormulaById2 = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int num3;
			if (!synthesisFormulaById2.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault = synthesisFormulaById2.GetValueOrDefault();
				num3 = valueOrDefault.ItemId;
			}
			num = num3;
			IStructureData structureData = (IStructureData)data;
			flag2 = ComposeController.Instance.CheckCanStructure(structureData.ConfigId);
			break;
		}
		case EComposeListType.Purification:
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int num2;
			if (!synthesisFormulaById.HasValue)
			{
				num2 = 0;
			}
			else
			{
				valueOrDefault = synthesisFormulaById.GetValueOrDefault();
				num2 = valueOrDefault.ItemId;
			}
			num = num2;
			IPurificationData purificationData = (IPurificationData)data;
			flag2 = ComposeModel.Instance.GetPurificationDataById(purificationData.ConfigId).IsUnlock != 0 && ComposeController.Instance.CheckCanPurification(purificationData.ConfigId);
			break;
		}
		case EComposeListType.Collect:
		{
			Nullable synthesisFormulaById3 = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int num4;
			if (!synthesisFormulaById3.HasValue)
			{
				num4 = 0;
			}
			else
			{
				valueOrDefault = synthesisFormulaById3.GetValueOrDefault();
				num4 = valueOrDefault.ItemId;
			}
			num = num4;
			ICollectData collectData = (ICollectData)data;
			flag2 = ComposeModel.Instance.GetCollectDataById(collectData.ConfigId).IsUnlock != 0 && ComposeController.Instance.CheckCanCollect(collectData.ConfigId);
			break;
		}
		case EComposeListType.Exchange:
		{
			num = data.ConfigId;
			IExchangeData exchangeData = (IExchangeData)data;
			flag2 = ComposeModel.Instance.GetExchangeDataById(exchangeData.ConfigId).IsUnlock != 0 && ComposeController.Instance.CheckCanExchange(exchangeData.ConfigId);
			break;
		}
		}
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
		if (itemConfigData != null)
		{
			bool isLimitForever = data.IsLimitForever;
			bool flag3 = data.TotalMakeCountInLimitTime > 0;
			CSharpScript.Game.Module.Common.MediumItemGrid.MediumItemGridComposeTag mediumItemGridComposeTag = new CSharpScript.Game.Module.Common.MediumItemGrid.MediumItemGridComposeTag
			{
				IsLimitTimeItem = (flag3 & isLimitForever),
				IsRefreshItem = (flag3 && !isLimitForever),
				BuffItem = (EMediumItemGridBuffType)itemConfigData.ItemBuffType
			};
			PropMediumItemGrid parameters = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = num,
				StarLevel = itemConfigData.QualityId,
				BottomTextId = itemConfigData.Name,
				IsProhibit = !flag,
				IsNewVisible = data.IsNew,
				IsDisable = (flag && !flag2),
				IsOmitBottomText = true,
				ComposeIconTag = (flag ? mediumItemGridComposeTag : null)
			};
			Apply(parameters);
			SetSelected(isSelected);
		}
	}
}
