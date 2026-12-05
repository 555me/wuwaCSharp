using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HonamiStoryMonsterLevelItem : StateExtraItemBase
{
	private enum ELevelStateType
	{
		Safe,
		Normal,
		Danger
	}

	private enum EComponentType
	{
		LevelText,
		LevelBgSprite,
		LevelIconSprite,
		LevelCircleSprite
	}

	private int OriginLevel;

	private int PlayerLevel;

	private int CurrentLevel;

	private ELevelStateType CurrentState;

	protected override void OnInitExtraParams(ExtraItemParams param)
	{
		int honamiStoryLevel = ((HonamiStoryLevelItemParams)param).HonamiStoryLevel;
		int powerLevel = HonamiStoryModel.Instance.PlayerData.PowerLevel;
		OriginLevel = honamiStoryLevel;
		int pollutionLevel = HonamiStoryModel.Instance.PollutionLevel;
		int valueOrDefault = (HonamiStoryModel.Instance.PollutionLevelMap?.GetValueOrDefault(pollutionLevel)?.MonsterEnhanceLevel).GetValueOrDefault();
		int newLevel = honamiStoryLevel + valueOrDefault + HonamiStoryModel.Instance.MonsterBaseEnhanceLevel;
		RefreshLevel(newLevel, powerLevel, isInit: true);
		if (!EventSystem.Instance.Has(EEventName.OnHonamiStoryPowerLevelUpdate, (Delegate)new Action<int, int>(OnRefreshPlayerLevel)))
		{
			EventSystem.Instance.Add(EEventName.OnHonamiStoryPowerLevelUpdate, (Delegate)new Action<int, int>(OnRefreshPlayerLevel));
		}
		if (!EventSystem.Instance.Has(EEventName.OnHonamiStoryPollutionUpdate, (Delegate)new Action<int>(OnRefreshPollutionLevel)))
		{
			EventSystem.Instance.Add<int>(EEventName.OnHonamiStoryPollutionUpdate, OnRefreshPollutionLevel);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryPowerLevelUpdate, (Delegate)new Action<int, int>(OnRefreshPlayerLevel));
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryPollutionUpdate, (Delegate)new Action<int>(OnRefreshPollutionLevel));
	}

	private void OnRefreshPollutionLevel(int monsterEnhanceLevel)
	{
		int newLevel = OriginLevel + monsterEnhanceLevel + HonamiStoryModel.Instance.MonsterBaseEnhanceLevel;
		RefreshLevel(newLevel, PlayerLevel);
	}

	private void OnRefreshPlayerLevel(int oldValue, int newValue)
	{
		RefreshLevel(CurrentLevel, newValue);
	}

	private void RefreshLevel(int newLevel, int playerLevel, bool isInit = false)
	{
		PlayerLevel = playerLevel;
		ELevelStateType levelState = GetLevelState(newLevel, playerLevel);
		if (isInit || CurrentState != levelState)
		{
			RefreshLevelState(levelState);
			CurrentState = levelState;
		}
		if (isInit || CurrentLevel != newLevel)
		{
			GetText(0).SetText(newLevel.ToString(), true);
			CurrentLevel = newLevel;
		}
	}

	private void RefreshLevelState(ELevelStateType state)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		string text = "#a5f3cbff";
		string text2 = "#a5f3cb99";
		switch (state)
		{
		case ELevelStateType.Normal:
			text = "#f8dc97ff";
			text2 = "#fae8bd99";
			break;
		case ELevelStateType.Danger:
			text = "#f47d89ff";
			text2 = "#90586099";
			break;
		}
		((UUIItem)GetText(0)).SetColor(FColor.FromHex(text));
		FColor color = FColor.FromHex(text2);
		((UUIItem)GetSprite(1)).SetColor(color);
		((UUIItem)GetSprite(2)).SetColor(color);
		((UUIItem)GetSprite(3)).SetColor(color);
	}

	private ELevelStateType GetLevelState(int newLevel, int playerLevel)
	{
		int num = playerLevel - newLevel;
		if (num > HonamiStoryModel.Instance.MonsterLevelSafeOffset)
		{
			return ELevelStateType.Safe;
		}
		if (num < HonamiStoryModel.Instance.MonsterLevelDangerOffset)
		{
			return ELevelStateType.Danger;
		}
		return ELevelStateType.Normal;
	}
}
