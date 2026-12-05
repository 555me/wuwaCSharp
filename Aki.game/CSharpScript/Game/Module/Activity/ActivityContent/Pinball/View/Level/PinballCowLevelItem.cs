using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballCowLevelItem : UiPanelBase
{
	private enum EComponent
	{
		TogItem,
		LockItem,
		SprIcon,
		FinishedItem
	}

	public Action<PinballLevelRecordData, IPinballLevelInfoData, UUIExtendToggle>? OnTogLevelClick;

	private PinballLevelRecordData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(data.LevelId);
		bool uIActive = IsLevelLock(data.LevelId);
		bool uIActive2 = data.PassStatus == EPinballLevelPassStatus.Perfect;
		GetItem(1).SetUIActive(uIActive);
		GetItem(3).SetUIActive(uIActive2);
		PinballLevelConfig value = pinballLevelConfigById.Value;
		SetTextureByPath(value.Icon, GetTexture(2));
	}

	public void SelectLevel()
	{
		OnTogClick();
	}

	private void OnTogClick()
	{
		if (Data != null)
		{
			PinballLevelInfoData arg = new PinballLevelInfoData
			{
				LevelId = Data.LevelId,
				RealLevelId = Data.LevelId,
				LevelLock = IsLevelLock(Data.LevelId),
				LevelLockTexts = GetLevelLockTexts(Data.LevelId),
				LevelScore = Data.LevelScore,
				ShowScore = true,
				ShowDesc = true
			};
			OnTogLevelClick?.Invoke(Data, arg, GetExtendToggle(0));
		}
	}
}
