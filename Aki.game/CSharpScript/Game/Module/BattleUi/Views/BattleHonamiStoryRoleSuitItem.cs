using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleHonamiStoryRoleSuitItem : UiPanelBase
{
	private enum EComponentType
	{
		Sprite
	}

	private UiBehaviorLevelSequence? LevelPlaySequence;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		LevelPlaySequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(LevelPlaySequence);
	}

	public void Refresh(HonamiStoryWeaponSuitActiveData? suitData, int suitPluginType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryPluginSubType value = HonamiStoryConfig.Instance.GetPluginSubType(suitPluginType).Value;
		string path = value.ActiveSpritePath;
		if (suitData != null)
		{
			int num = suitData.CurCount - suitData.NeedCount;
			if (num >= 0)
			{
				path = value.ActiveAllSpritePath;
			}
			else if (num == -1)
			{
				path = value.ActiveOneSpritePath;
			}
		}
		SetSpriteByPath(path, GetSprite(0), setSize: true);
	}

	public void PlayBurst()
	{
		LevelPlaySequence?.StopPrevSequence(needEvent: false, toLastFrame: true);
		LevelPlaySequence?.PlaySequence("Burst");
	}
}
