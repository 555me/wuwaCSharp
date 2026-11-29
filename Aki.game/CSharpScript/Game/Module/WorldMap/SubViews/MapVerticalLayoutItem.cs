using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class MapVerticalLayoutItem : GridProxyAbstract<IMapSubViewListItemData>
{
	public static class EComponent
	{
		public const int TextLeft = 0;

		public const int TextRight = 1;

		public const int BtnHelp = 2;

		public const int Icon = 3;

		public const int Sprite = 4;

		public const int SpriteScaleIcon = 5;
	}

	private IMapSubViewListItemData? _data;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnClickCb));
		BtnBindInfo = list2;
	}

	public override void Refresh(IMapSubViewListItemData data, bool isSelected, int gridIndex)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		_data = data;
		if (!string.IsNullOrEmpty(data.LeftText))
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(data.LeftText, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.LeftTextId);
		}
		if (!string.IsNullOrEmpty(data.RightText))
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText(data.RightText, true);
			}
		}
		else if (!string.IsNullOrEmpty(data.RightTextId))
		{
			UUIText? text4 = GetText(1);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.RightTextId);
		}
		else
		{
			UUIText? text5 = GetText(1);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(false);
			}
		}
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(data.ShowBtnHelp);
		}
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.ShowIcon);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.ShowSprite);
		}
		UUISprite? sprite2 = GetSprite(5);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.ShowScaleIcon);
		}
		if (data.ShowScaleIcon)
		{
			SetSpriteByPath(data.ScaleIconPath, GetSprite(5), setSize: true);
		}
	}

	private void OnBtnClickCb()
	{
		_data?.OnBtnClickCb?.Invoke();
	}
}
