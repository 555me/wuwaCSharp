using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

internal class ChatItemGrid : GridProxyAbstract<ChatItemData>
{
	private static class EChatComponents
	{
		public const int ChatItem = 0;

		public const int RoleTexture = 1;

		public const int NameText = 2;

		public const int ContentText = 3;

		public const int HeadGreyItem = 4;

		public const int ContentGreyItem = 5;
	}

	private LevelSequencePlayer? ViewSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	public override void Refresh(ChatItemData data, bool isSelected, int gridIndex)
	{
		string text = PlotModel.Instance.PlotTextReplacer.Replace(data.Name) ?? data.Name;
		string text2 = PlotModel.Instance.PlotTextReplacer.Replace(data.Message) ?? data.Message;
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText(text, true);
		}
		UUIText? text4 = GetText(3);
		if (text4 != null)
		{
			text4.SetText(text2, true);
		}
		if (!StringUtils.IsEmpty(data.Icon))
		{
			SetTextureByPath(data.Icon, GetTexture(1));
		}
		RefreshItemModes(data.DisplayMode);
	}

	private void RefreshItemModes(ChatItemDisplayMode? mode)
	{
		if (mode == ChatItemDisplayMode.Start)
		{
			ViewSequencePlayer?.PlayLevelSequenceByName("Start");
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		else if (mode == ChatItemDisplayMode.GreyOnly)
		{
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(5);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
		}
		else if (mode == ChatItemDisplayMode.Close)
		{
			ViewSequencePlayer?.PlayLevelSequenceByName("Close");
			UUIItem? item5 = GetItem(4);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(5);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
		}
	}
}
