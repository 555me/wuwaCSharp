using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;

public class LifePointDrawViewModel
{
	public LifePointDrawActivityData? LifePointDrawActivityData;

	public int GroupId;

	private int SelectChallengeId;

	private LifePointDrawDetailView? Panel;

	public void RegisterView(LifePointDrawDetailView view)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Panel = view;
		LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(GroupId).Value;
		SelectChallengeId = value.ChallengeList(0);
	}

	public void OnSelectChallenge(int challengeId)
	{
		SelectChallengeId = challengeId;
		RefreshLayout();
		RefreshDifficultTexture();
		RefreshRewardLayout();
		RefreshTitleText();
		RefreshDescText();
		SaveCurrentChallengeRedDotState();
		PlaySwitchSequence();
	}

	public void RefreshLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(GroupId).Value;
		Panel?.RefreshLayout(value.GetChallengeListArray());
	}

	public void OnShowView()
	{
		RefreshLayout();
		RefreshNumSprite();
		RefreshDifficultTexture();
		RefreshRewardLayout();
		RefreshTitleText();
		RefreshDescText();
		SaveCurrentChallengeRedDotState();
	}

	public bool CheckChallengeIfSelect(int challengeId)
	{
		return SelectChallengeId == challengeId;
	}

	public bool GetChallengeLockState(int challengeId)
	{
		return !LifePointDrawModel.Instance.GetChallengeRequireFinishState(LifePointDrawActivityData.Id, challengeId);
	}

	private void RefreshNumSprite()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(GroupId).Value;
		string levelNumResource = value.LevelNumResource;
		Panel?.RefreshLevelNumSprite(levelNumResource);
	}

	private void RefreshTitleText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LifePointChallenge value = LifePointDrawConfig.Instance.GetLifePointChallengeById(SelectChallengeId).Value;
		string name = value.Name;
		Panel?.ShowRightUpTitle(name);
	}

	private void RefreshDescText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LifePointChallenge value = LifePointDrawConfig.Instance.GetLifePointChallengeById(SelectChallengeId).Value;
		string desc = value.Desc;
		Panel?.ShowDescText(desc);
	}

	private void PlaySwitchSequence()
	{
		Panel?.PlaySwitchSequence();
	}

	private void RefreshDifficultTexture()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LifePointChallenge value = LifePointDrawConfig.Instance.GetLifePointChallengeById(SelectChallengeId).Value;
		string difficultTexture = value.DifficultTexture;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(difficultTexture);
		Panel?.RefreshDifficultTexture(resourcePath);
	}

	public string GetChallengeTitleId(int challengeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LifePointChallenge value = LifePointDrawConfig.Instance.GetLifePointChallengeById(challengeId).Value;
		return value.SubTitle;
	}

	public void RefreshRewardLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LifePointChallenge value = LifePointDrawConfig.Instance.GetLifePointChallengeById(SelectChallengeId).Value;
		int rewardId = value.RewardId;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(rewardId);
		Panel?.RefreshRewardLayout(dropPackagePreviewItemList);
	}

	public bool GetCurrentChallengeFinishRewardState()
	{
		if (ActivityModel.Instance.GetActivityById(LifePointDrawActivityData.Id) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			return lifePointDrawActivityData.GetChallengeIfGetReward(SelectChallengeId);
		}
		return false;
	}

	public bool GetChallengeFinishState(int challengeId)
	{
		if (ActivityModel.Instance.GetActivityById(LifePointDrawActivityData.Id) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			return lifePointDrawActivityData.GetChallengeIfGetReward(challengeId);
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
		LifePointDrawModel.Instance.SaveChallengeRedDotState(LifePointDrawActivityData.Id, currentChallengeId);
		EventSystem.Instance.Emit(EEventName.RefreshLifePointDrawGroupRedDot, GroupId);
		EventSystem.Instance.Emit(EEventName.RefreshLifePointDrawChallengeRedDot, currentChallengeId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, LifePointDrawActivityData.Id);
	}
}
