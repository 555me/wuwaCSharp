using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballLevelItem : UiPanelBase
{
	private enum EComponent
	{
		TogItem,
		StarLayout,
		StarItem,
		LockItem,
		NumItem
	}

	public Action<PinballLevelRecordData, IPinballLevelInfoData, UUIExtendToggle>? OnTogLevelClick;

	private PinballLevelRecordData? Data;

	private GenericLayout<PinballLevelStarItem, IPinballLevelStarData>? StarLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action<EToggleState>)((EToggleState _) =>
		{
			OnTogClick();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<PinballLevelStarItem, IPinballLevelStarData>((UUILayoutBase)(object)GetHorizontalLayout(1), InitStarItem);
	}

	private PinballLevelStarItem InitStarItem()
	{
		return new PinballLevelStarItem();
	}

	private bool IsLevelLock(int levelId)
	{
		return PinballModel.Instance.ActivityData.GetLevelLockStatus(levelId) != EPinballChapterLevelLockStatus.Activated;
	}

	private string GetLevelLockTexts(int levelId)
	{
		return PinballModel.Instance.ActivityData.GetLevelPreConditionLockTexts(levelId);
	}

	public void Refresh(PinballLevelRecordData data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(data.LevelId);
		PinballLevelConfig value = pinballLevelConfigById.Value;
		int starCondLength = value.StarCondLength;
		List<IPinballLevelStarData> list = new List<IPinballLevelStarData>();
		for (int i = 0; i < starCondLength; i++)
		{
			value = pinballLevelConfigById.Value;
			int num = value.StarCond(i);
			bool passed = Array.IndexOf(data.LevelStarConditionIds, num) >= 0;
			PinballLevelStarData item = new PinballLevelStarData
			{
				ConditionId = num,
				Passed = passed
			};
			list.Add(item);
		}
		StarLayout.RefreshByData(list);
		bool flag = IsLevelLock(data.LevelId);
		GetItem(3).SetUIActive(flag);
		GetItem(4).SetUIActive(!flag);
	}

	public void SelectLevel()
	{
		OnTogClick();
	}

	private void OnTogClick()
	{
		if (Data != null)
		{
			bool value = IsLevelLock(Data.LevelId);
			string levelLockTexts = GetLevelLockTexts(Data.LevelId);
			PinballLevelInfoData arg = new PinballLevelInfoData
			{
				LevelId = Data.LevelId,
				RealLevelId = Data.LevelId,
				LevelStarConditionIds = Data.LevelStarConditionIds,
				LevelLock = value,
				LevelLockTexts = levelLockTexts,
				ShowStar = true,
				ShowReward = true,
				RewardReceived = (Data.LevelStarConditionIds.Length != 0)
			};
			OnTogLevelClick?.Invoke(Data, arg, GetExtendToggle(0));
		}
	}
}
