using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisLevelDetailGridView : GridProxyAbstract<Tetris>
{
	private Nullable ChallengeConfig;

	private bool IsSelected;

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
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnTetrisChallengeStateUpdate, (Delegate)new Action<int>(OnTetrisChallengeStateUpdate));
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnTetrisChallengeStateUpdate, (Delegate)new Action<int>(OnTetrisChallengeStateUpdate));
	}

	public override void Refresh(Tetris data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ChallengeConfig = data;
		RefreshTitle();
		RefreshLockAndComplete();
	}

	public int? GetChallengeDifficulty()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!ChallengeConfig.HasValue)
		{
			return null;
		}
		Tetris value = ChallengeConfig.Value;
		return value.Mode;
	}

	private void RefreshLockAndComplete()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData != null && ChallengeConfig.HasValue)
		{
			Tetris value = ChallengeConfig.Value;
			bool flag = tetrisData.CheckPreChallengeComplete(value.Id);
			value = ChallengeConfig.Value;
			bool uIActive = tetrisData.CheckChallengeComplete(value.Id);
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshTitle()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable challengeConfig = ref ChallengeConfig;
		string text;
		if (challengeConfig.HasValue)
		{
			Tetris valueOrDefault = challengeConfig.GetValueOrDefault();
			if (valueOrDefault.Mode == 0)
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

	public void SetToggleActive(bool selected)
	{
		IsSelected = selected;
		RefreshToggleState();
		SetClickRedDotState();
	}

	private void RefreshToggleState()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityTetrisController.Instance.GetTetrisData() != null && ChallengeConfig.HasValue)
		{
			EToggleState val = (EToggleState)0;
			if (IsSelected)
			{
				val = (EToggleState)1;
			}
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, false);
			}
		}
	}

	private void OnTetrisChallengeStateUpdate(int challengeId)
	{
		RefreshLockAndComplete();
		RefreshToggleState();
	}

	private void OnClickedEnterButton(EToggleState state)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if (ChallengeConfig.HasValue && ActivityTetrisController.Instance.GetTetrisData() != null)
		{
			TetrisLevelDetailView obj = UiManager.Instance.GetViewByName(EUiViewName.TetrisLevelDetailView) as TetrisLevelDetailView;
			Tetris value = ChallengeConfig.Value;
			obj.ChangeDifficultyIndex(value.Mode);
			if ((int)state == 1)
			{
				SetClickRedDotState();
			}
		}
	}

	public void SetClickRedDotState()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityTetrisController.Instance.ActivityId;
		ActivityModel instance = ActivityModel.Instance;
		Tetris value = ChallengeConfig.Value;
		instance.SaveActivityData(activityId, 10001, value.Id, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
