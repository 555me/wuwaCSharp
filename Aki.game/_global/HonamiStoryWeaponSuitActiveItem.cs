using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.HonamiStory.Data;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryWeaponSuitActiveItem : UiPanelBase
{
	private enum EHonamiStoryWeaponSuitActiveItemComponent
	{
		Sprite
	}

	private enum EHonamiStoryWeaponSuitActiveItemIndex
	{
		InActive,
		ActiveOne,
		ActiveAll
	}

	private const int START_SHOW_MIN_COUNT = 2;

	private UiBehaviorLevelSequence? LevelPlaySequence;

	private bool LastActiveStatus;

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

	public void Refresh(IHonamiStoryWeaponSuitData data)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int suitId = data.SuitId;
		HonamiStoryWeaponSuitActiveData honamiStoryWeaponSuitActiveData = data.EquipData?.IsSuitActivate(suitId);
		CSharpScript.Game.Module.HonamiStory.Data.HonamiStoryWeaponSuitData weaponSuitData = HonamiStoryModel.Instance.GetWeaponSuitData(suitId);
		HonamiStoryPluginSubType value = HonamiStoryConfig.Instance.GetPluginSubType(weaponSuitData.WeaponPluginType).Value;
		EHonamiStoryWeaponSuitActiveItemIndex eHonamiStoryWeaponSuitActiveItemIndex = EHonamiStoryWeaponSuitActiveItemIndex.InActive;
		if (honamiStoryWeaponSuitActiveData != null)
		{
			int num = honamiStoryWeaponSuitActiveData.NeedCount - 2;
			int num2 = honamiStoryWeaponSuitActiveData.CurCount - num;
			bool flag = honamiStoryWeaponSuitActiveData.CurCount >= honamiStoryWeaponSuitActiveData.NeedCount;
			if (flag && flag != LastActiveStatus)
			{
				LevelPlaySequence?.PlaySequence("Burst");
			}
			LastActiveStatus = flag;
			eHonamiStoryWeaponSuitActiveItemIndex = ((num2 >= 2) ? EHonamiStoryWeaponSuitActiveItemIndex.ActiveAll : ((num2 >= 1) ? EHonamiStoryWeaponSuitActiveItemIndex.ActiveOne : EHonamiStoryWeaponSuitActiveItemIndex.InActive));
		}
		string text = eHonamiStoryWeaponSuitActiveItemIndex switch
		{
			EHonamiStoryWeaponSuitActiveItemIndex.InActive => value.ActiveSpritePath, 
			EHonamiStoryWeaponSuitActiveItemIndex.ActiveOne => value.ActiveOneSpritePath, 
			EHonamiStoryWeaponSuitActiveItemIndex.ActiveAll => value.ActiveAllSpritePath, 
			_ => value.ActiveSpritePath, 
		};
		if (!string.IsNullOrEmpty(text))
		{
			SetSpriteByPath(text, GetSprite(0), setSize: true);
		}
	}
}
