using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle.View;

public class EncircleLevelDetailGridView : GridProxyAbstract<int>
{
	private int ChallengeId;

	private bool IsFinish;

	private bool IsPrevFinish;

	private Nullable ChallengeConfig;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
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
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add((Action)OnClickToggleOnUndetermined);
		}
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<EncircleChallengePb>(EEventName.EncircleDataUpdate, OnEncircleDataUpdate);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.EncircleDataUpdate, (Delegate)new Action<EncircleChallengePb>(OnEncircleDataUpdate));
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		RefreshView(data);
		RefreshDesc();
	}

	public int? GetChallengeDifficulty()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!ChallengeConfig.HasValue)
		{
			return null;
		}
		EncircleChallenge value = ChallengeConfig.Value;
		return value.Difficulty;
	}

	private void RefreshDesc()
	{
		string textStringId = "EncircleLevelType_Single";
		if (GetChallengeDifficulty() == 1)
		{
			textStringId = "EncircleLevelType_Couple";
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId);
	}

	private void RefreshView(int data)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ChallengeId = data;
		ChallengeConfig = ActivityEncircleConfig.Instance.GetEncircleChallengeConfig(ChallengeId);
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		IsFinish = encircleData.CheckChallengeComplete(ChallengeId);
		EncircleChallenge value = ChallengeConfig.Value;
		int isPrevFinish;
		if (value.PreId != 0)
		{
			value = ChallengeConfig.Value;
			isPrevFinish = (encircleData.CheckChallengeComplete(value.PreId) ? 1 : 0);
		}
		else
		{
			isPrevFinish = 1;
		}
		IsPrevFinish = (byte)isPrevFinish != 0;
		if (IsPrevFinish)
		{
			SetToggleActive();
		}
		RefreshComplete();
		RefreshRecord();
	}

	private void RefreshRecord()
	{
		if (IsFinish)
		{
			ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
			UUIText? text = GetText(4);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(4), "Encircle_FewestSteps", new _003C_003Ez__ReadOnlySingleElementList<object>(encircleData.GetChallengeRecord(ChallengeId)));
		}
		else
		{
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
	}

	private void RefreshComplete()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(IsFinish);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(IsPrevFinish);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(!IsPrevFinish);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(IsPrevFinish ? 1 : 2), false, false, false);
		}
	}

	public void SetToggleActive()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		SetClickRedDotState();
	}

	private void OnEncircleDataUpdate(EncircleChallengePb newData)
	{
		RefreshView(ChallengeId);
	}

	private void OnClickToggleOnUndetermined()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ActivityEncircleConfig instance = ActivityEncircleConfig.Instance;
		EncircleChallenge value = ChallengeConfig.Value;
		value = instance.GetEncircleChallengeConfig(value.PreId).Value;
		string levelTitle = value.LevelTitle;
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(levelTitle, levelTitle);
		ScrollingTipsController.Instance.ShowTipsByTextId("Encirle_DifficultyLockTips_Text", multiTextByKey);
	}

	private void OnClickedEnterButton(EToggleState state)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		if (ChallengeConfig.HasValue && IsPrevFinish)
		{
			EncircleLevelDetailView obj = UiManager.Instance.GetViewByName(EUiViewName.EncircleLevelDetailView) as EncircleLevelDetailView;
			EncircleChallenge value = ChallengeConfig.Value;
			obj.ChangeDifficultyIndex(value.Difficulty);
			if ((int)state == 1)
			{
				SetClickRedDotState();
			}
		}
	}

	public void SetClickRedDotState()
	{
		int activityId = ActivityEncircleController.Instance.ActivityId;
		ActivityModel.Instance.SaveActivityData(activityId, 10001, ChallengeId, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
