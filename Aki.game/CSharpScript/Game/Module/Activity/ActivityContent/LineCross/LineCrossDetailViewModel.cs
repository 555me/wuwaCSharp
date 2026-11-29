using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossDetailViewModel
{
	private int SelectChallengeId;

	public int GroupId;

	public int GridIndex;

	public LineCrossActivityData? LineCrossActivityData { get; set; }

	private LineCrossDetailView? Panel { get; set; }

	public void RegisterView(LineCrossDetailView view)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Panel = view;
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(GroupId).Value;
		SelectChallengeId = value.ChallengeList(0);
		for (int i = 0; i < value.ChallengeListLength; i++)
		{
			int num = value.ChallengeList(i);
			if (!LineCrossModel.Instance.GetChallengeFinishState(LineCrossActivityData.Id, num))
			{
				SelectChallengeId = num;
				break;
			}
		}
	}

	public void OnSelectChallenge(int challengeId)
	{
		SelectChallengeId = challengeId;
		RefreshRewardLayout();
		RefreshTitleText();
		RefreshDifficultDescText();
		RefreshDescText();
		RefreshDifficultSelection();
		SaveCurrentChallengeRedDotState();
		PlaySwitchSequence();
	}

	public void OnShowView()
	{
		RefreshRewardLayout();
		RefreshNumSprite();
		RefreshDescText();
		RefreshTitleText();
		RefreshDifficultDescText();
		RefreshDifficultItem();
		RefreshDifficultSelection();
		RefreshMiddle();
		SaveCurrentChallengeRedDotState();
	}

	public bool GetCurrentChallengeFinishRewardState()
	{
		if (ActivityModel.Instance.GetActivityById(LineCrossActivityData.Id) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetChallengeIfGetReward(SelectChallengeId);
		}
		return false;
	}

	public void RefreshRewardLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LineCrossChallenge value = LineCrossConfig.Instance.GetLineCrossChallengeById(SelectChallengeId).Value;
		int rewardId = value.RewardId;
		if (rewardId != 0)
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(rewardId);
			Panel?.RefreshRewardLayout(dropPackagePreviewItemList);
		}
	}

	private void RefreshDifficultItem()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(GroupId).Value;
		int[] dataList = value.GetChallengeListArray() ?? Array.Empty<int>();
		Panel?.RefreshDifficultItem(dataList, SelectChallengeId);
	}

	private void RefreshDifficultSelection()
	{
		Panel?.RefreshDifficultItemSelection(SelectChallengeId);
	}

	private void RefreshNumSprite()
	{
		int num = GridIndex + 1;
		Panel?.RefreshNumText(num);
	}

	private void RefreshTitleText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LineCrossChallenge value = LineCrossConfig.Instance.GetLineCrossChallengeById(SelectChallengeId).Value;
		string name = value.Name;
		Panel?.RefreshTitleText(name);
	}

	private void RefreshDifficultDescText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LineCrossChallenge value = LineCrossConfig.Instance.GetLineCrossChallengeById(SelectChallengeId).Value;
		string difficultDesc = value.DifficultDesc;
		Panel?.RefreshDifficultDescText(difficultDesc);
	}

	private void RefreshDescText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LineCrossChallenge value = LineCrossConfig.Instance.GetLineCrossChallengeById(SelectChallengeId).Value;
		string desc = value.Desc;
		Panel?.ShowDescText(desc);
	}

	private void RefreshMiddle()
	{
		bool ifHiddenGroup = LineCrossModel.Instance.GetIfHiddenGroup(LineCrossActivityData.Id, GroupId);
		ELineCrossGroupState groupState = LineCrossModel.Instance.GetGroupState(LineCrossActivityData.Id, GroupId);
		Panel?.RefreshMiddleByChallengeState(ifHiddenGroup, groupState);
	}

	private void PlaySwitchSequence()
	{
		Panel?.PlaySwitchSequence();
	}

	public string GetChallengeTitleId(int challengeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossChallenge value = LineCrossConfig.Instance.GetLineCrossChallengeById(challengeId).Value;
		return value.SubTitle;
	}

	public bool GetChallengeLockState(int challengeId)
	{
		return !LineCrossModel.Instance.GetChallengeRequireFinishState(LineCrossActivityData.Id, challengeId);
	}

	public bool GetChallengeFinishState(int challengeId)
	{
		if (ActivityModel.Instance.GetActivityById(LineCrossActivityData.Id) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetChallengeIfGetReward(challengeId);
		}
		return false;
	}

	public int GetCurrentChallengeId()
	{
		return SelectChallengeId;
	}

	public void SaveCurrentChallengeRedDotState()
	{
		int currentChallengeId = GetCurrentChallengeId();
		LineCrossModel.Instance.SaveChallengeRedDotState(LineCrossActivityData.Id, currentChallengeId);
		EventSystem.Instance.Emit(EEventName.RefreshLineCrossGroupRedDot, GroupId);
		EventSystem.Instance.Emit(EEventName.RefreshLineCrossChallengeRedDot, currentChallengeId);
	}
}
