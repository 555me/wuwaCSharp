using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

public class ItemTipsCharacterComponent : TipsBaseSubComponent
{
	private class EChildType
	{
		public const int ElementText = 0;

		public const int ElementTexture = 1;

		public const int BackgroundText = 2;

		public const int GetWayItem = 3;
	}

	private TipsCharacterData? Data;

	public ItemTipsCharacterComponent(UUIItem rootUiItem)
		: base(rootUiItem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByResourceIdAsync("UiItem_TipsRole", rootUiItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(3).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data = null;
			ItemTipsModel.Instance.SetCurrentItemTipsData(null);
		}
	}

	public override void Refresh(ItemTipsData data)
	{
		TipsCharacterData tipsCharacterData = (TipsCharacterData)data;
		Action action = () =>
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			Data = tipsCharacterData;
			ItemTipsModel.Instance.SetCurrentItemTipsData(tipsCharacterData);
			ElementInfo elementConfig = tipsCharacterData.GetElementConfig();
			UUITexture texture = GetTexture(1);
			SetElementIcon(elementConfig.Icon, texture, elementConfig.Id);
			((UUIItem)texture).SetColor(FColor.FromHex(elementConfig.ElementColor));
			LguiUtil.Instance.SetLocalTextNew(GetText(0), elementConfig.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), tipsCharacterData.GetRoleIntroduction());
		};
		if (InAsyncLoading())
		{
			OperationMap["Refresh"] = action;
		}
		else
		{
			action();
		}
	}
}
