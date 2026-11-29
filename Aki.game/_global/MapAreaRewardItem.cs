using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MapAreaRewardItem : GridProxyAbstract<DailyActivityDefine.IActivityGoalData>
{
	private enum ERewardItemNode
	{
		TxtValue,
		BtnReward,
		SpriteUnfinished,
		SpriteClaimed,
		SpriteFinished,
		SpriteBackground,
		NiagaraWait,
		NiagaraGet,
		RedDot
	}

	private DailyActivityDefine.IActivityGoalData RewardData;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly Action GetRewardCallback;

	private readonly Action<RewardPopupData> OpenRewardCallback;

	public EDailyActiveState? DailyActiveState { get; set; }

	public MapAreaRewardItem(Action getRewardCallback, Action<RewardPopupData> openRewardCallback)
	{
		GetRewardCallback = getRewardCallback;
		OpenRewardCallback = openRewardCallback;
	}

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
		((UUIItem)GetUiNiagara(6)).SetAlpha(0f);
		((UUIItem)GetUiNiagara(7)).SetUIActive(false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
	}

	public override void Refresh(DailyActivityDefine.IActivityGoalData data, bool isSelected, int gridIndex)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		RewardData = data;
		SetRewardGoalValue(data.Goal);
		if (DailyActiveState != data.State)
		{
			RefreshRewardState(data.State, !DailyActiveState.HasValue);
		}
		else if (DailyActiveState == EDailyActiveState.FinishedAndTaken)
		{
			((UUIItem)GetUiNiagara(7)).SetUIActive(false);
		}
		bool flag = data.State != EDailyActiveState.Unfinished;
		UUIText text = GetText(0);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
	}

	public void RefreshSelf()
	{
		Refresh(RewardData, isSelected: false, 0);
	}

	public void SetRewardGoalValue(int value)
	{
		GetText(0).SetText(value.ToString(), true);
	}

	public void RefreshRewardState(EDailyActiveState state, bool isInit)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		List<UUISprite> list = new List<UUISprite>
		{
			GetSprite(4),
			GetSprite(2),
			GetSprite(3)
		};
		for (int i = 0; i < list.Count; i++)
		{
			((UUIItem)list[i]).SetUIActive(i + 1 == (int)state);
		}
		GetItem(8).SetUIActive(state == EDailyActiveState.FinishedAndNotTaken);
		((UUIItem)GetUiNiagara(6)).SetAlpha((float)((state == EDailyActiveState.FinishedAndNotTaken) ? 1 : 0));
		if ((state == EDailyActiveState.FinishedAndNotTaken) & isInit)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Activate");
		}
		FColor color = FColor.FromHex((state == EDailyActiveState.Unfinished) ? "00000033" : "F3EAAB1E");
		((UUIItem)GetSprite(5)).SetColor(color);
		DailyActiveState = state;
	}

	private void ClickRewardButton()
	{
		EDailyActiveState? dailyActiveState = DailyActiveState;
		if (dailyActiveState.HasValue)
		{
			switch (dailyActiveState.GetValueOrDefault())
			{
			case EDailyActiveState.Unfinished:
				RefreshRewardPopup(isClaimed: false);
				break;
			case EDailyActiveState.FinishedAndNotTaken:
				GetRewardCallback?.Invoke();
				break;
			case EDailyActiveState.FinishedAndTaken:
				RefreshRewardPopup(isClaimed: true);
				break;
			}
		}
	}

	private void RefreshRewardPopup(bool isClaimed)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> rewards = RewardData.Rewards;
		List<DailyActivityDefine.RewardTuple> list = new List<DailyActivityDefine.RewardTuple>();
		foreach (TItem item2 in rewards)
		{
			DailyActivityDefine.RewardTuple item = new DailyActivityDefine.RewardTuple
			{
				Id = item2.ItemData.ItemId,
				Num = item2.Count,
				Received = isClaimed
			};
			list.Add(item);
		}
		RewardPopupData obj = new RewardPopupData
		{
			RewardLists = list,
			MountItem = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(1)).RootUIComp),
			PosBias = new FVector(0f, -20f, 0f)
		};
		OpenRewardCallback?.Invoke(obj);
	}
}
