using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BlackCoastRewardItem : GridProxyAbstract<BlackCoastProgressRewardData>
{
	private class ERewardItemNode
	{
		public const int TxtGoal = 0;

		public const int BtnReward = 1;

		public const int SpriteUnfinished = 2;

		public const int SpriteClaimed = 3;

		public const int SpriteFinished = 4;

		public const int SpriteBackground = 5;

		public const int NiagaraWait = 6;

		public const int NiagaraGet = 7;

		public const int RedDot = 8;
	}

	private const int Y_BIAS = 30;

	private EActivityTaskState? RewardState;

	private BlackCoastProgressRewardData Data;

	public Action? RequestGetAllAvailableReward;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ClickRewardButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUINiagara? uiNiagara = GetUiNiagara(6);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetAlpha(0f);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(6);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(true);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(7);
		if (uiNiagara3 != null)
		{
			((UUIItem)uiNiagara3).SetUIActive(false);
		}
	}

	public override void Refresh(BlackCoastProgressRewardData rewardData, bool isSelected, int gridIndex)
	{
		Data = rewardData;
		EActivityTaskState state = rewardData.GetState();
		SetRewardGoalValue(rewardData.Goal);
		RefreshRewardState(state, !RewardState.HasValue);
	}

	public void SetRewardGoalValue(int value)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(value.ToString(), true);
		}
	}

	public void RefreshRewardState(EActivityTaskState state, bool isInit)
	{
		UUINiagara uiNiagara = GetUiNiagara(7);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		if (uiNiagara != null)
		{
			((UActorComponent)uiNiagara).Deactivate();
		}
		if (!isInit && RewardState == state)
		{
			return;
		}
		UUISprite[] array = new UUISprite[3]
		{
			GetSprite(4),
			GetSprite(2),
			GetSprite(3)
		};
		for (int i = 0; i < array.Length; i++)
		{
			((UUIItem)array[i]).SetUIActive(i == (int)state);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(state == EActivityTaskState.FinishedAndUnclaimed);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(6);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetAlpha((float)((state == EActivityTaskState.FinishedAndUnclaimed) ? 1 : 0));
		}
		if (state == EActivityTaskState.FinishedAndClaimed && !isInit)
		{
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(true);
			}
			if (uiNiagara != null)
			{
				uiNiagara.ActivateSystem(true);
			}
		}
		RewardState = state;
	}

	private void ClickRewardButton()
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
				RequestGetAllAvailableReward?.Invoke();
				break;
			case EActivityTaskState.FinishedAndClaimed:
				RefreshRewardPopup(isClaimed: true);
				break;
			}
		}
	}

	private void RefreshRewardPopup(bool isClaimed)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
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
			MountItem = ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get(),
			PosBias = new FVector(0f, 30f, 0f)
		};
		EventSystem.Instance.Emit(EEventName.RefreshRewardPopUp, p);
	}
}
