using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MapExploreStoryItem : GridProxyAbstract<IMapExploreStoryItemData>
{
	private enum EChildType
	{
		ItemRoot,
		TxtTitle,
		TxtContent,
		ItemRootLocked,
		TxtContentLocked,
		ItemTitleRoot
	}

	private LevelSequencePlayer Sequence;

	private IMapExploreStoryItemData ItemData;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		Sequence = new LevelSequencePlayer(RootItem);
		Sequence.BindSequenceCloseEvent(SequenceCloseEvent);
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
		Sequence?.Clear();
	}

	private void SetTextNew(EChildType index, string text = null)
	{
		UUIText text2 = GetText((int)index);
		if (!string.IsNullOrEmpty(text))
		{
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
		}
		else if (text2 != null)
		{
			text2.SetText("", true);
		}
	}

	public override void Refresh(IMapExploreStoryItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		SetTextNew(EChildType.TxtTitle, data.StoryTitle);
		SetTextNew(EChildType.TxtContent, data.StoryContent);
		SetTextNew(EChildType.TxtContentLocked, data.LockedDesc);
		if (data.IsOpen && data.IsNewOpen == false)
		{
			SetOpenState();
		}
		else
		{
			SetLockedState();
		}
	}

	private void SetOpenState()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!string.IsNullOrEmpty(ItemData?.StoryTitle));
		}
	}

	private void SetLockedState()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void PlayNewOpenAnim()
	{
		Sequence?.PlayLevelSequenceByName("Unlock");
	}

	private void SequenceCloseEvent(string sequenceName)
	{
		if (!(sequenceName != "Unlock"))
		{
			SetOpenState();
		}
	}
}
