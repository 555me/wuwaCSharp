using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AdventureGuide;
using UnrealEngine;

public class NewSoundDetectTabItemTitleItem : SyncGridProxyAbstract<NewSoundDetectTabItemData>
{
	private enum ENewSoundDetectTabItemTitleItem
	{
		Toggle,
		Title,
		Icon,
		PanelWithIconBg,
		PanelNoIconBg
	}

	private int Area;

	private bool IsVisible;

	public Action<int, bool>? OnClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleStateChange)) };
	}

	public override void Refresh(NewSoundDetectTabItemData data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Area = data.Area;
		IsVisible = data.IsVisible;
		EToggleState val = (EToggleState)(data.IsVisible ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TabTextId);
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetSpriteByPath(data.IconPath, GetSprite(2), setSize: false);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!string.IsNullOrEmpty(data.IconPath));
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!string.IsNullOrEmpty(data.IconPath));
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(string.IsNullOrEmpty(data.IconPath));
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		if (OnClickCallBack != null)
		{
			OnClickCallBack(Area, !IsVisible);
		}
	}
}
