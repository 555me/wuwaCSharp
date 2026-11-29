using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceSeriesItem : UiPanelBase
{
	private UUIExtendToggle? ExtendToggle;

	private Action<int, UUIExtendToggle, bool>? OnClickCallback;

	private Action<int, UUIExtendToggle, InstanceDetectionDynamicData?>? OnClickCallbackOnlyOneGrid;

	private Func<int, bool>? CanShowRedDot;

	private TimerHandle? TimerHandle;

	private int TitleOrInstanceId;

	private bool IsSelect;

	private bool IsOnlyOneGrid;

	private Action? TimerRefreshFunction;

	private bool NeedOnTimer;

	public InstanceDetectionDynamicData? CurrentData;

	public string? SubtitleTextId;

	public string[]? SubtitleTextArgs;

	public bool HasOverrideFinishState;

	public bool OverrideFinishState;

	public string? IconRightPath;

	private InstanceDungeonViewModelBase? ParentModel;

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as InstanceDungeonViewModelBase;
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickExtendToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		EventSystem.Instance.Add<int>(EEventName.OnChallengeInstanceRedDot, OnChallengeInstanceRedDot);
		ExtendToggle = GetExtendToggle(0);
		ExtendToggle.SetToggleState((EToggleState)0, false, false, false);
		ExtendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			OnTimer();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnChallengeInstanceRedDot, OnChallengeInstanceRedDot);
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void OnTimer()
	{
		if (NeedOnTimer)
		{
			TimerRefreshFunction?.Invoke();
		}
	}

	public UUIText GetTitleText()
	{
		return GetText(3);
	}

	private void RefreshSubTitle(Dictionary<int, string> subTitle)
	{
		int? num = null;
		string textStringId = null;
		foreach (var (value, text2) in subTitle)
		{
			num = value;
			textStringId = text2;
		}
		if (num == 1)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId);
		}
		else if (num == 2)
		{
			int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(TitleOrInstanceId, WorldLevelModel.Instance.CurWorldLevel);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "RecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(recommendLevel));
		}
		else if (num == 3 && !string.IsNullOrEmpty(SubtitleTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), SubtitleTextId, SubtitleTextArgs ?? Array.Empty<string>());
		}
	}

	private void RefreshByTowerDefense()
	{
		if (TowerDefenseController.Instance.CheckIsInstanceUnlock(TitleOrInstanceId))
		{
			bool flag = TowerDefenseController.Instance.CheckInstancePassedByInstanceId(TitleOrInstanceId);
			if (TowerDefenseController.Instance.CheckIsChallengeInstanceByInstanceId(TitleOrInstanceId))
			{
				string passTimeContentByInstanceId = TowerDefenseController.Instance.GetPassTimeContentByInstanceId(TitleOrInstanceId);
				if (flag)
				{
					LguiUtil.Instance.SetLocalTextNew(GetText(8), "TowerDefenceBestTime", new _003C_003Ez__ReadOnlySingleElementList<object>(passTimeContentByInstanceId));
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(GetText(8), "Text_NotFinished_Text");
				}
			}
			else
			{
				int recordByInstanceId = TowerDefenseController.Instance.GetRecordByInstanceId(TitleOrInstanceId);
				LguiUtil.Instance.SetLocalTextNew(GetText(8), "TowerDefence_GPint", new _003C_003Ez__ReadOnlySingleElementList<object>(recordByInstanceId));
			}
			GetItem(6).SetUIActive(flag);
			GetItem(7).SetUIActive(false);
			return;
		}
		string text = TowerDefenseController.Instance.BuildInstanceCountDownText(TitleOrInstanceId);
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
		GetItem(7).SetUIActive(true);
		GetItem(6).SetUIActive(false);
	}

	private bool RefreshInOnlyOneGrid(bool isSelect)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(TitleOrInstanceId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		InstanceDungeon val = config.Value;
		instance.SetLocalTextNew(text, val.MapName);
		if (isSelect && OnClickCallbackOnlyOneGrid != null)
		{
			OnClickCallbackOnlyOneGrid(TitleOrInstanceId, ExtendToggle, CurrentData);
		}
		val = config.Value;
		string difficultyIcon = val.DifficultyIcon;
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		SetTextureByPath(difficultyIcon, GetTexture(2));
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		val = config.Value;
		Dictionary<int, string> dictionary = val.SubTitle();
		if (dictionary != null && dictionary.Count > 0)
		{
			RefreshSubTitle(dictionary);
		}
		else
		{
			if (TowerDefenseController.Instance.CheckInUiFlow())
			{
				RefreshByTowerDefense();
				return false;
			}
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text3 = GetText(8);
			object textStringId;
			if (!config.HasValue)
			{
				textStringId = null;
			}
			else
			{
				val = config.GetValueOrDefault();
				textStringId = val.SubInstanceTitle;
			}
			instance2.TrySetLocalTextNew(text3, (string?)textStringId);
		}
		return true;
	}

	private void RefreshNotOnlyOneGrid()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable titleConfig = InstanceDungeonConfig.Instance.GetTitleConfig(TitleOrInstanceId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		InstanceDungeonTitle value = titleConfig.Value;
		instance.SetLocalTextNew(text, value.CommonText);
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		value = titleConfig.Value;
		string iconTexture = value.IconTexture;
		if (!string.IsNullOrEmpty(iconTexture))
		{
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			SetTextureByPath(iconTexture, GetTexture(2));
		}
	}

	public void Update(int data, bool isSelect, bool isOnlyOneGrid = false)
	{
		TitleOrInstanceId = data;
		IsSelect = isSelect;
		IsOnlyOneGrid = isOnlyOneGrid;
		ExtendToggle.SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), false, false, false);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(isSelect);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		TrySetTextureByPath(IconRightPath, GetTexture(10));
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		RefreshRedDot();
		if (!isOnlyOneGrid)
		{
			RefreshNotOnlyOneGrid();
		}
		else if (!RefreshInOnlyOneGrid(isSelect))
		{
			return;
		}
		NeedOnTimer = CheckNeedOnTimer(TitleOrInstanceId);
		if (NeedOnTimer)
		{
			TimerRefreshFunction?.Invoke();
		}
		UpdateLockOrFirstReward(isOnlyOneGrid);
		UpdateFinishState();
	}

	public void UpdateSubtitleByText(string text)
	{
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void RefreshSubtitleByIdAndArgs()
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(8), SubtitleTextId, SubtitleTextArgs ?? Array.Empty<string>());
	}

	private bool CheckNeedOnTimer(int id)
	{
		if (ActivityMowingController.Instance.IsMowingInstanceDungeon(id))
		{
			ActivityMowingData mowingActivityData = ActivityMowingController.Instance.GetMowingActivityData();
			if (mowingActivityData == null)
			{
				return false;
			}
			TimerRefreshFunction = RefreshMowingInstance;
			bool activityLevelUnlockState = mowingActivityData.GetActivityLevelUnlockState(id);
			if (activityLevelUnlockState)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(8), "ActivityMowing_Point", new _003C_003Ez__ReadOnlySingleElementList<object>(mowingActivityData.GetLevelMaxPoint(id)));
			}
			return !activityLevelUnlockState;
		}
		return false;
	}

	private void RefreshMowingInstance()
	{
		ActivityMowingData mowingActivityData = ActivityMowingController.Instance.GetMowingActivityData();
		if (mowingActivityData != null)
		{
			string activityLevelCountdownText = mowingActivityData.GetActivityLevelCountdownText(TitleOrInstanceId);
			GetText(8).SetText(activityLevelCountdownText, true);
			if (string.IsNullOrEmpty(activityLevelCountdownText))
			{
				NeedOnTimer = false;
				Update(TitleOrInstanceId, IsSelect, IsOnlyOneGrid);
			}
		}
	}

	private void UpdateFinishState()
	{
		if (HasOverrideFinishState)
		{
			GetItem(6).SetUIActive(OverrideFinishState);
		}
	}

	private void OnChallengeInstanceRedDot(int instanceId)
	{
		if (ParentModel.InstanceByTitleMap.TryGetValue(TitleOrInstanceId, out List<int> value) && value.Contains(instanceId))
		{
			RefreshRedDot();
		}
	}

	public void BindClickCallback(Action<int, UUIExtendToggle, bool> onClickCallback)
	{
		OnClickCallback = onClickCallback;
	}

	public void BindClickCallbackOnlyOneGrid(Action<int, UUIExtendToggle, InstanceDetectionDynamicData?> onClickCallback)
	{
		OnClickCallbackOnlyOneGrid = onClickCallback;
	}

	public void BindCanShowRedDot(Func<int, bool> canShowRedDot)
	{
		CanShowRedDot = canShowRedDot;
	}

	private void OnClickExtendToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			IsSelect = true;
			if (OnClickCallback != null)
			{
				OnClickCallback(TitleOrInstanceId, ExtendToggle, IsSelect);
			}
			if (OnClickCallbackOnlyOneGrid != null)
			{
				OnClickCallbackOnlyOneGrid(TitleOrInstanceId, ExtendToggle, CurrentData);
			}
		}
	}

	private void UpdateLockOrFirstReward(bool isOnlyOneGrid)
	{
		bool instanceItemLockStateGetter = InstanceDungeonEntranceController.Instance.GetInstanceItemLockStateGetter(TitleOrInstanceId);
		GetItem(4).SetUIActive(!isOnlyOneGrid);
		if (isOnlyOneGrid)
		{
			if (instanceItemLockStateGetter)
			{
				GetItem(7).SetUIActive(true);
				GetItem(6).SetUIActive(false);
			}
			else if (ExchangeRewardModel.Instance.IsFinishInstance(TitleOrInstanceId))
			{
				GetItem(7).SetUIActive(false);
				GetItem(6).SetUIActive(true);
			}
			else
			{
				GetItem(7).SetUIActive(false);
				GetItem(6).SetUIActive(false);
			}
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool uIActive = (IsSelect = (int)state == 1);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshRedDot()
	{
		if (CanShowRedDot != null && CanShowRedDot(TitleOrInstanceId))
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}
}
