using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SevenHillsRewardBoxItem : GridProxyAbstract<LongShanScoreRewardData>
{
	private class ERewardItemNode
	{
		public const int SpriteProgressBar = 0;

		public const int BtnReward = 1;

		public const int SpriteUnfinished = 2;

		public const int SpriteClaimed = 3;

		public const int SpriteReceived = 4;

		public const int ItemRedDot = 5;

		public const int TextGoal = 6;

		public const int NiagaraClaimed = 7;

		public const int NiagaraReceived = 8;
	}

	private float Y_BIAS = 30f;

	private LongShanScoreRewardData? Data;

	private EActivityTaskState? RewardState;

	public ActivityLongShanData? ActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickRewardButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		((UUIItem)GetUiNiagara(7)).SetAlpha(0f);
		((UUIItem)GetUiNiagara(7)).SetUIActive(true);
		((UUIItem)GetUiNiagara(8)).SetUIActive(false);
	}

	public override void Refresh(LongShanScoreRewardData rewardData, bool isSelected, int gridIndex)
	{
		Data = rewardData;
		EActivityTaskState state = rewardData.GetState();
		GetText(6).SetText(rewardData.Goal.ToString(), true);
		RefreshRewardState(state);
	}

	public void RefreshRewardState(EActivityTaskState state)
	{
		UUINiagara uiNiagara = GetUiNiagara(8);
		((UUIItem)uiNiagara).SetUIActive(false);
		((UActorComponent)uiNiagara).Deactivate();
		((UUIItem)GetSprite(2)).SetUIActive(state == EActivityTaskState.Active);
		((UUIItem)GetSprite(3)).SetUIActive(state == EActivityTaskState.FinishedAndUnclaimed);
		((UUIItem)GetSprite(4)).SetUIActive(state == EActivityTaskState.FinishedAndClaimed);
		GetItem(5).SetUIActive(state == EActivityTaskState.FinishedAndUnclaimed);
		float scoreRewardRelativeProgress = ActivityData.GetScoreRewardRelativeProgress(Data.Id);
		GetSprite(0).SetFillAmount(scoreRewardRelativeProgress);
		((UUIItem)GetUiNiagara(7)).SetAlpha((float)((state == EActivityTaskState.FinishedAndUnclaimed) ? 1 : 0));
		if (RewardState == EActivityTaskState.FinishedAndUnclaimed && state == EActivityTaskState.FinishedAndClaimed)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
			uiNiagara.ActivateSystem(true);
		}
		RewardState = state;
	}

	private void OnClickRewardButton()
	{
		EActivityTaskState? rewardState = RewardState;
		if (rewardState.HasValue)
		{
			switch (rewardState.GetValueOrDefault())
			{
			case EActivityTaskState.Active:
				RefreshRewardPopup(isClaimed: false);
				break;
			case EActivityTaskState.FinishedAndUnclaimed:
				RequestGetAllAvailableReward();
				break;
			case EActivityTaskState.FinishedAndClaimed:
				RefreshRewardPopup(isClaimed: true);
				break;
			}
		}
	}

	private void RequestGetAllAvailableReward()
	{
		List<int> list = new List<int>(ActivityData.GetAllAvailableScoreRewardIds());
		if (list.Count > 0)
		{
			ActivityLongShanController.Instance.RequestScoreReward(ActivityData.Id, list);
		}
	}

	private void RefreshRewardPopup(bool isClaimed)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		List<DailyActivityDefine.RewardTuple> list = new List<DailyActivityDefine.RewardTuple>();
		foreach (TItem item2 in Data.GetPreviewReward())
		{
			DailyActivityDefine.RewardTuple item = new DailyActivityDefine.RewardTuple
			{
				Id = item2.ItemData.ItemId,
				Num = item2.Count,
				Received = isClaimed
			};
			list.Add(item);
		}
		RewardPopupData p = new RewardPopupData
		{
			RewardLists = list,
			MountItem = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(1)).RootUIComp),
			PosBias = new FVector(0f, Y_BIAS, 0f)
		};
		EventSystem.Instance.Emit(EEventName.RefreshRewardPopUp, p);
	}
}
