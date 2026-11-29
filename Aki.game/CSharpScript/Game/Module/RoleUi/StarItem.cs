using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi;

public class StarItem : GridProxyAbstract<IStarItemData>
{
	private class EStarItemDefine
	{
		public const int ImgStarOnItem = 0;

		public const int ImgStarOffItem = 1;

		public const int ImgStarNextItem = 2;

		public const int ActiveNiagara = 3;

		public const int ImgStarLoopItem = 4;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		SetImgStarLoopItemActive(active: false);
	}

	public override void SetActive(bool active)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(active);
		}
	}

	public override void Refresh(IStarItemData data, bool isSelected, int gridIndex)
	{
		SetImgStarOnActive(data.StarOnActive);
		SetImgStarOffActive(data.StarOffActive);
		SetImgStarNextActive(data.StarNextActive);
		SetImgStarLoopItemActive(data.StarLoopActive);
		if (data.PlayActivateSequence)
		{
			PlayActiveSequence();
		}
		if (data.PlayLoopSequence)
		{
			PlayAutoLoopSequence();
		}
	}

	public void SetImgStarOnActive(bool active)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void SetImgStarOffActive(bool active)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void SetImgStarNextActive(bool active)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void SetImgStarLoopItemActive(bool active)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void PlayAutoLoopSequence()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("AutoLoop");
	}

	public void PlayActiveSequence()
	{
		SetImgStarOnActive(active: true);
		SetImgStarOffActive(active: false);
		LevelSequencePlayer?.PlayLevelSequenceByName("Active");
	}
}
