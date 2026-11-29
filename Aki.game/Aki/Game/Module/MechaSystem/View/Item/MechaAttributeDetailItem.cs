using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.Module.MechaSystem.Data;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaAttributeDetailItem : GridProxyAbstract<MechaAttrDisplayData>
{
	private static class EComponents
	{
		public const int ToggleBase = 0;

		public const int SpriteBase = 1;

		public const int AttrIconTexture = 2;

		public const int AttrNameText = 3;

		public const int AttrBaseValue = 4;

		public const int AttrAddValue = 5;

		public const int Arrow = 6;

		public const int PanelDescription = 7;

		public const int TextDescription = 8;
	}

	private LevelSequencePlayer LevelSequencePlayer;

	private MechaAttrDisplayData? Data;

	private string DescriptionTextId = string.Empty;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleEvent));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		UUIItem rootComponent = ((ULGUIBehaviour)extendToggle).GetRootComponent();
		if (rootComponent != null)
		{
			rootComponent.SetUIActive(true);
		}
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	public override void Refresh(MechaAttrDisplayData data, bool isSelected, int gridIndex)
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		(string, string, string, string, string) mechaAttributeDetailItemInfo = data.GetMechaAttributeDetailItemInfo();
		string item = mechaAttributeDetailItemInfo.Item1;
		string item2 = mechaAttributeDetailItemInfo.Item2;
		string item3 = mechaAttributeDetailItemInfo.Item3;
		string item4 = mechaAttributeDetailItemInfo.Item4;
		DescriptionTextId = mechaAttributeDetailItemInfo.Item5;
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).useChangeColor = !data.DisplayBg;
		}
		SetTextureByPath(item, GetTexture(2));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), item2);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(item3, true);
		}
		UUIText text2 = GetText(5);
		if (text2 != null)
		{
			if (!string.IsNullOrWhiteSpace(item4))
			{
				((UUIItem)text2).SetUIActive(true);
				text2.SetText(item4, true);
			}
			else
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
		if (!string.IsNullOrWhiteSpace(DescriptionTextId))
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)(data.ExpandDescription ? 1 : 0), false, false, false);
			}
			UUIItem? item5 = GetItem(6);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(7);
			if (item6 != null)
			{
				item6.SetUIActive(data.ExpandDescription);
			}
			UUIText text3 = GetText(8);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(data.ExpandDescription);
				LguiUtil.Instance.SetLocalTextNew(text3, DescriptionTextId);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
			UUIItem? item7 = GetItem(6);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
			UUIItem? item8 = GetItem(7);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
			UUIText? text4 = GetText(8);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(false);
			}
		}
	}

	private bool CanClickLikeToggle()
	{
		return !string.IsNullOrWhiteSpace(DescriptionTextId);
	}

	protected void ToggleEvent(EToggleState bState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)bState == 1;
		if (Data != null)
		{
			Data.ExpandDescription = flag;
		}
		UUIText? text = GetText(8);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlayLevelSequenceByName(flag ? "Show" : "Hide");
	}
}
