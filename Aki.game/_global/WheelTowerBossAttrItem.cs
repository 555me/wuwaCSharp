using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerBossAttrItem : UiPanelBase
{
	private GenericLayout<WheelTowerBossTagItem, int>? TagLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<WheelTowerBossTagItem> gridProxyCreateFunction = CreateTagItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		TagLayout = new GenericLayout<WheelTowerBossTagItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void Refresh(IWheelTowerBossAttrData attrData)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		string text = ConfigMultiTextLang.GetLocalTextNew(attrData.AttrName, (string)null) ?? string.Empty;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_BossAttr_Level", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { attrData.AttrLevel, text }));
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(attrData.ElementId);
		if (elementConfig.HasValue)
		{
			ElementInfo value = elementConfig.Value;
			SetTextureByPath(value.Icon, GetTexture(0));
		}
		TagLayout?.RefreshByData(attrData.TagIdList);
	}

	private WheelTowerBossTagItem CreateTagItem()
	{
		return new WheelTowerBossTagItem();
	}
}
