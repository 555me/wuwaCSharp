using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class TipsMaterialData : ItemTipsData
{
	public string MaterialType;

	public string? FunctionSpritePath;

	public int Num;

	public string TxtEffect;

	public string[] TxtEffectArgs;

	public bool EffectAutoLocalText = true;

	public string TxtDescription;

	public InventoryDefine.EItemType? ItemConfigType;

	public string? ExTxtDescription;

	public TipsMaterialData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.Normal;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(ConfigId);
		MaterialType = itemConfigData.TypeDescription;
		ItemConfigType = itemConfigData.ItemType;
		FunctionSpritePath = GetItemBuffIconPathByBuffType((EMediumItemGridBuffType)itemConfigData.ItemBuffType);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ConfigId, IncId);
		Num = itemCountByConfigId;
		TxtEffect = itemConfigData.AttributesDescription;
		TxtEffectArgs = itemConfigData.AttributesDescriptionArgs;
		TxtDescription = itemConfigData.BgDescription;
		if (itemConfigData.ExpiredConvertItemMap.Count > 0)
		{
			using Dictionary<int, int>.Enumerator enumerator = itemConfigData.ExpiredConvertItemMap.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(current.Key);
				ExTxtDescription = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("AutoConvertText_ItemDes", (string)null), new string[2]
				{
					current.Value.ToString(),
					ConfigMultiTextLang.GetLocalTextNew(itemConfigData2.Name, (string)null)
				});
			}
		}
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(ConfigId, IncId);
		if (commonItemData != null && commonItemData.IsLimitTimeItem())
		{
			long endTime = commonItemData.GetEndTime();
			DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp((double)endTime * TimeUtil.Instance.Millisecond);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Text_ItemExpired_text", (string)null);
			LimitTimeTxt = StringUtils.Format(localTextNew, new string[3]
			{
				dataFromTimeStamp.Month.ToString("D2"),
				dataFromTimeStamp.Day.ToString("D2"),
				dataFromTimeStamp.Hour.ToString("D2") + ":" + dataFromTimeStamp.Minute.ToString("D2")
			});
		}
		TryApplyConsoleExtraPayGiftPreview();
	}

	private void TryApplyConsoleExtraPayGiftPreview()
	{
		IPreviewPayGiftEntry previewPayGiftEntry = PayShopModel.Instance?.TryGetPreviewPayGiftEntry(ConfigId);
		if (previewPayGiftEntry != null)
		{
			if (LimitTimeTxt == null && previewPayGiftEntry.EndStampSec > 0)
			{
				DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(previewPayGiftEntry.EndStampSec);
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Text_ItemExpired_text", (string)null);
				LimitTimeTxt = StringUtils.Format(localTextNew, new string[3]
				{
					dataFromTimeStamp.Month.ToString(),
					dataFromTimeStamp.Day.ToString(),
					dataFromTimeStamp.Hour + ":" + dataFromTimeStamp.Minute
				});
			}
			if (!StringUtils.IsEmpty(previewPayGiftEntry.Title))
			{
				Title = previewPayGiftEntry.Title;
			}
			if (!StringUtils.IsEmpty(previewPayGiftEntry.RewardListDesc))
			{
				TxtEffect = previewPayGiftEntry.RewardListDesc;
				TxtDescription = "";
			}
			EffectAutoLocalText = false;
			Num = 1;
		}
	}

	private string? GetItemBuffIconPathByBuffType(EMediumItemGridBuffType? buffIconType)
	{
		MediumItemGridModel instance = MediumItemGridModel.Instance;
		return buffIconType switch
		{
			EMediumItemGridBuffType.Attack => instance.AttackBuffSpritePath, 
			EMediumItemGridBuffType.Defense => instance.DefenseBuffSpritePath, 
			EMediumItemGridBuffType.RestoreHealth => instance.RestoreHealthBuffSpritePath, 
			EMediumItemGridBuffType.Recharge => instance.RechargeBuffSpritePath, 
			EMediumItemGridBuffType.Resurrection => instance.ResurrectionBuffSpritePath, 
			EMediumItemGridBuffType.Explore => instance.ExploreBuffSpritePath, 
			_ => null, 
		};
	}

	protected override bool OnIsShowIconBig()
	{
		if (ItemConfigType != InventoryDefine.EItemType.Phantom && ItemConfigType != InventoryDefine.EItemType.MotorFrame && ItemConfigType != InventoryDefine.EItemType.MotorSkin)
		{
			return ItemConfigType == InventoryDefine.EItemType.WeaponSkin;
		}
		return true;
	}
}
