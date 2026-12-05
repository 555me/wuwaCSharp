using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonSingleConsumeComponent : UiPanelBase
{
	private enum ECommonSingleConsumeComponent
	{
		ConsumeTexture,
		ConsumeText,
		OwnTexture,
		OwnText,
		MaterialItem,
		StrengthItem,
		CostRootItem,
		MaterialRootItem
	}

	protected ButtonItem? StrengthItem;

	protected ConsumeItem? ConsumeItem;

	protected bool EnoughMoney = true;

	public CommonSingleConsumeComponent(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		StrengthItem = new ButtonItem(GetItem(5));
		ConsumeItem = new ConsumeItem(GetItem(4));
	}

	protected override void OnBeforeDestroy()
	{
		StrengthItem.Destroy();
		StrengthItem = null;
	}

	public void UpdateComponent(int moneyId, int costCount, TCommonSingleConsumeData? singleConsumeData)
	{
		SetMaxState(inMax: false);
		ConsumeItemData data = null;
		if (singleConsumeData != null)
		{
			data = ConsumeItemUtil.GetConsumeItemData(singleConsumeData.ItemData, singleConsumeData.Count);
		}
		ConsumeItem.UpdateItem(data);
		UUIText text = GetText(1);
		UUITexture texture = GetTexture(0);
		UUIText text2 = GetText(3);
		int playerMoney = PlayerInfoModel.Instance.GetPlayerMoney(moneyId);
		EnoughMoney = UiComponentUtil.SetMoneyState(text, text2, costCount, playerMoney);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(moneyId);
		SetTextureByPath(itemConfigData.Icon, texture);
	}

	public void UpdateComponentOnlyConsume(TCommonSingleConsumeData? singleConsumeData)
	{
		SetMaxState(inMax: false);
		GetItem(6).SetUIActive(false);
		ConsumeItemData data = null;
		if (singleConsumeData != null)
		{
			data = ConsumeItemUtil.GetConsumeItemData(singleConsumeData.ItemData, singleConsumeData.Count);
		}
		ConsumeItem.UpdateItem(data);
	}

	public void SetMaxState(bool inMax)
	{
		GetItem(6).SetUIActive(!inMax);
		GetItem(7).SetUIActive(!inMax);
		StrengthItem.SetEnableClick(!inMax);
		if (inMax)
		{
			StrengthItem.SetLocalText("ReachMaxLevelStage");
		}
		else
		{
			StrengthItem.SetLocalText("WeaponResonanceText");
		}
	}

	public void SetStrengthFunction(TCommonSingleConsumeFunction strengthFunction)
	{
		StrengthItem.SetFunction((int dataId) =>
		{
			strengthFunction(dataId);
		});
	}

	public void SetStrengthItemLocalText(string textId, params object[] args)
	{
		StrengthItem.SetLocalText(textId, args);
	}

	public void SetConsumeFunction(TCommonSingleConsumeFunction consumeFunction)
	{
		ConsumeItem.SetButtonFunction((int? dataId, int? _) =>
		{
			consumeFunction(dataId);
		});
	}

	public bool GetEnoughMoney()
	{
		return EnoughMoney;
	}
}
