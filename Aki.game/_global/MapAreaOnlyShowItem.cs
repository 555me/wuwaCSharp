using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MapAreaOnlyShowItem : UiPanelBase
{
	private enum EChildType
	{
		TextureAreaIcon,
		SpriteMask1,
		SpriteMask2,
		SpriteMask3,
		SpriteMask4,
		SpriteMaskLine
	}

	[StaticVariableRuleIgnore]
	private static readonly string[] lockKeys = new string[4] { "Unlock01", "Unlock02", "Unlock03", "Unlock04" };

	private LevelSequencePlayer? Sequence;

	private int Index;

	private IMapAreaOnlyShowItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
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
		Sequence?.BindSequenceCloseEvent(SequenceCloseEvent);
	}

	public void Refresh(IMapAreaOnlyShowItemData data, int? index = null)
	{
		Index = index.GetValueOrDefault();
		Data = data;
		StopSequenceToFirst();
		if (data.OpenCount > 0 || data.NewOpenCount > 0)
		{
			SetTextureByPath(data.IconPath, GetTexture(0));
		}
		for (int i = 0; i < 4; i++)
		{
			bool flag = i < data.OpenCount;
			UUISprite? sprite = GetSprite(1 + i);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(!flag);
			}
			if (!flag && i < data.OpenCount + data.NewOpenCount)
			{
				Sequence?.PlayLevelSequenceByName(lockKeys[i]);
			}
		}
		bool uIActive = data.OpenCount + data.NewOpenCount < 4;
		UUISprite? sprite2 = GetSprite(5);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(uIActive);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Sequence?.Clear();
		Sequence = null;
	}

	private void SequenceCloseEvent(string sequenceName)
	{
		if (sequenceName != "Unlock04".ToString())
		{
			return;
		}
		IMapAreaOnlyShowItemData? data = Data;
		if ((data == null || data.NewOpenCount != 0) && IsUiActiveInHierarchy())
		{
			LevelSequencePlayer? sequence = Sequence;
			if (sequence == null || !sequence.IsPlayingSequence("Unlock04"))
			{
				Sequence?.PlayLevelSequenceByName("Complete");
			}
		}
	}

	public void StopSequenceToFirst()
	{
		Sequence?.StopPlayingSequence();
		Sequence?.PlayLevelSequenceByName("FirstStart");
	}
}
