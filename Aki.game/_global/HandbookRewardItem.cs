using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HandbookRewardItem : GridProxyAbstract<int>
{
	private class ERewardItemNode
	{
		public const int TxtValueUnFinished = 0;

		public const int BtnReward = 1;

		public const int SpriteUnfinished = 2;

		public const int SpriteClaimed = 3;

		public const int SpriteFinished = 4;

		public const int SpriteBackground = 5;

		public const int NiagaraWait = 6;

		public const int NiagaraGet = 7;

		public const int RedDot = 8;

		public const int TxtValueFinished = 9;

		public const int TxtValueReceivable = 10;
	}

	private EHandbookRewardState? RewardState;

	private HandbookRewardData Data;

	private const int Y_BIAS = 30;

	private const string REWARD_BACKGROUND_COLOR_UNFINISHED = "00000033";

	private const string REWARD_BACKGROUND_COLOR_FINISHED = "F3EAAB1E";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUINiagara)),
			(7, typeof(UUINiagara)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(ClickRewardButton)) };
	}

	protected override void OnStart()
	{
		((UUIItem)GetUiNiagara(6)).SetAlpha(0f);
		((UUIItem)GetUiNiagara(6)).SetUIActive(true);
		((UUIItem)GetUiNiagara(7)).SetUIActive(false);
	}

	public override void Refresh(int rewardId, bool isSelected, int gridIndex)
	{
		HandbookRewardData handbookRewardDataById = MoonChasingModel.Instance.GetHandbookRewardDataById(rewardId);
		if (handbookRewardDataById != null)
		{
			Data = handbookRewardDataById;
			int handbookUnlockCount = MoonChasingModel.Instance.GetHandbookUnlockCount();
			EHandbookRewardState state = handbookRewardDataById.GetState(handbookUnlockCount);
			SetRewardGoalValue(state, handbookRewardDataById.Goal);
			RefreshRewardState(state, !RewardState.HasValue);
		}
	}

	public void SetRewardGoalValue(EHandbookRewardState state, int value)
	{
		UUIText[] array = new UUIText[3]
		{
			GetText(0),
			GetText(10),
			GetText(9)
		};
		for (int i = 0; i < array.Length; i++)
		{
			bool flag = i == (int)state;
			((UUIItem)array[i]).SetUIActive(flag);
			if (flag)
			{
				array[i].SetText(value.ToString(), true);
			}
		}
	}

	public void RefreshRewardState(EHandbookRewardState state, bool isInit)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara uiNiagara = GetUiNiagara(7);
		((UUIItem)uiNiagara).SetUIActive(false);
		((UActorComponent)uiNiagara).Deactivate();
		if (isInit || RewardState != state)
		{
			UUISprite[] array = new UUISprite[3]
			{
				GetSprite(2),
				GetSprite(4),
				GetSprite(3)
			};
			for (int i = 0; i < array.Length; i++)
			{
				((UUIItem)array[i]).SetUIActive(i == (int)state);
			}
			GetItem(8).SetUIActive(state == EHandbookRewardState.FinishedAndUnclaimed);
			FColor color = FColor.FromHex((state == EHandbookRewardState.Active) ? "00000033" : "F3EAAB1E");
			((UUIItem)GetSprite(5)).SetColor(color);
			((UUIItem)GetUiNiagara(6)).SetAlpha((float)((state == EHandbookRewardState.FinishedAndUnclaimed) ? 1 : 0));
			if (state == EHandbookRewardState.FinishedAndClaimed && !isInit)
			{
				((UUIItem)uiNiagara).SetUIActive(true);
				uiNiagara.ActivateSystem(true);
			}
			RewardState = state;
		}
	}

	private void ClickRewardButton()
	{
		EHandbookRewardState? rewardState = RewardState;
		if (rewardState.HasValue)
		{
			switch (rewardState.GetValueOrDefault())
			{
			case EHandbookRewardState.Active:
				RefreshRewardPopup(isClaimed: false);
				break;
			case EHandbookRewardState.FinishedAndUnclaimed:
				RequestGetAllAvailableReward();
				break;
			case EHandbookRewardState.FinishedAndClaimed:
				RefreshRewardPopup(isClaimed: true);
				break;
			}
		}
	}

	private void RequestGetAllAvailableReward()
	{
		MoonChasingController.Instance.RequestAllAvailableHandbookReward();
	}

	private void RefreshRewardPopup(bool isClaimed)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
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
			PosBias = new FVector(0f, 30f, 0f)
		};
		EventSystem.Instance.Emit(EEventName.RefreshRewardPopUp, p);
	}
}
