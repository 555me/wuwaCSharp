using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MapExplorePlayProgressItem : GridProxyAbstract<IExplorePlayProgressItemData>
{
	private enum EChildType
	{
		IconRoot,
		LockedIcon,
		ToBeCompletedIcon,
		CompletedIcon,
		HiddenPoint,
		ProgressBar
	}

	private LevelSequencePlayer? Sequence;

	private IExplorePlayProgressItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		Sequence = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(IExplorePlayProgressItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UpdatePlayPointType();
		if (data.LastPlayPointState.HasValue)
		{
			UpdatePlayPointState(data.LastPlayPointState.Value);
		}
		else
		{
			UpdatePlayPointState(data.PlayPointState);
		}
	}

	public void UpdatePlayPointType()
	{
		if (Data.IgnoreHiddenType == true)
		{
			((UUIItem)GetSprite(4)).SetUIActive(false);
		}
		else if (Data.PlayPointType == EPlayPointType.Hidden)
		{
			((UUIItem)GetSprite(4)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetSprite(4)).SetUIActive(false);
		}
	}

	private void UpdatePlayPointState(EPlayPointState playPointState)
	{
		((UUIItem)GetSprite(1)).SetUIActive(false);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(false);
		switch (playPointState)
		{
		case EPlayPointState.Locked:
			((UUIItem)GetSprite(1)).SetUIActive(true);
			GetSprite(5).SetFillAmount(0f);
			break;
		case EPlayPointState.ToBeCompleted:
			((UUIItem)GetSprite(2)).SetUIActive(true);
			GetSprite(5).SetFillAmount(0f);
			break;
		case EPlayPointState.Completed:
			((UUIItem)GetSprite(3)).SetUIActive(true);
			GetSprite(5).SetFillAmount(1f);
			break;
		}
	}

	public void CheckPlayStateChanged()
	{
		if (Data.LastPlayPointState.HasValue)
		{
			Sequence?.PlayLevelSequenceByName("Complete");
			UpdatePlayPointState(Data.PlayPointState);
			Data.LastPlayPointState = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		Sequence?.Clear();
		Sequence = null;
	}
}
