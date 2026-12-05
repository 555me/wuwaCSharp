using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeDifficultyTabItem : GridProxyAbstract<MatchThreeLevel>
{
	private Nullable LevelConfig;

	private bool IsSelected;

	private bool IsPrevFinish = true;

	private int NormalLevelId;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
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
		span2[num] = (0, new Action<EToggleState>(OnClickedEnterButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.OnMatchThreeChallengeStateUpdate, OnChallengeStateUpdate);
	}

	public void SetNormalLevelId(int normalLevelId)
	{
		NormalLevelId = normalLevelId;
	}

	public override void Refresh(MatchThreeLevel data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		LevelConfig = data;
		RefreshTitle();
		RefreshLockAndComplete();
	}

	public void SetToggleActive(bool selected)
	{
		IsSelected = selected;
		RefreshToggleState();
	}

	private void RefreshTitle()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable levelConfig = ref LevelConfig;
		string text;
		if (levelConfig.HasValue)
		{
			MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
			if (valueOrDefault.Difficulty == 0)
			{
				text = "Tetristext_06";
				goto IL_0030;
			}
		}
		text = "Tetristext_07";
		goto IL_0030;
		IL_0030:
		string textStringId = text;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
	}

	private void RefreshLockAndComplete()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ActivityMatchThreeData matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
		if (matchThreeData != null && LevelConfig.HasValue)
		{
			MatchThreeLevel value = LevelConfig.Value;
			IsPrevFinish = value.Difficulty <= 0 || NormalLevelId <= 0 || matchThreeData.CheckChallengeComplete(NormalLevelId);
			value = LevelConfig.Value;
			bool flag = matchThreeData.CheckChallengeComplete(value.Id);
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(!IsPrevFinish);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(flag && IsPrevFinish);
			}
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			RefreshToggleState();
		}
	}

	private void RefreshToggleState()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bLockStateOnSelect = IsPrevFinish;
			extendToggle.SetToggleState((EToggleState)(IsSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnClickedEnterButton(EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (LevelConfig.HasValue && (int)state == 1)
		{
			(UiManager.Instance.GetViewByName(EUiViewName.MatchThreeLevelDetailView) as MatchThreeLevelDetailView)?.ChangeDifficultyIndex(GridIndex);
		}
	}

	private void OnChallengeStateUpdate(int challengeId)
	{
		RefreshLockAndComplete();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnMatchThreeChallengeStateUpdate, OnChallengeStateUpdate);
	}
}
