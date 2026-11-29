using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ShopButton : BattleChildView
{
	private enum EChildType
	{
		ShopButton,
		RedDotItem
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedShopButton));
		BtnBindInfo = list2;
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		RedDotController.Instance.BindRedDot(ERedDotName.BattleViewShopButton, GetItem(1));
	}

	public override void Reset()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.BattleViewShopButton);
		base.Reset();
	}

	private void OnClickedShopButton()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("BattleViewShopId");
		if (intConfig.HasValue)
		{
			ShopController.Instance.OpenShop(intConfig.Value);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.FirstOpenShop, value: false);
		}
	}
}
