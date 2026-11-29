using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchDungeonSettleItem : UiPanelBase
{
	private class EComponent
	{
		public const int CardSpine = 0;

		public const int CardNameText = 1;

		public const int CardContributionText = 2;

		public const int TotalDayText = 3;

		public const int NewRecordDayItem = 4;

		public const int TotalCoinText = 5;

		public const int NewRecordCoinItem = 6;

		public const int DayMaxCoinText = 7;

		public const int RewardItem = 8;

		public const int TechnologyRewardText = 9;

		public const int TechnologyUpItem = 10;

		public const int UnlockRootItem = 11;

		public const int UnlockRewardLayout = 12;

		public const int WeekScoreItem = 13;

		public const int ScoreText = 14;

		public const int EndlessTipText = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchDungeonSettleItem _003C_003E4__this;

		public FloroRanchPlaySettleData data;

		private FloroRanchCardData _003CcardData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchDungeonSettleItem floroRanchDungeonSettleItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0267;
					}
					floroRanchDungeonSettleItem.SettleData = data;
					floroRanchDungeonSettleItem.GetItem(4).SetAlpha(0f);
					floroRanchDungeonSettleItem.GetItem(6).SetAlpha(0f);
					floroRanchDungeonSettleItem.GetItem(10).SetAlpha(0f);
					floroRanchDungeonSettleItem.GetText(3).SetText(data.TotalDays.ToString(), true);
					long totalCoin = data.TotalCoin;
					floroRanchDungeonSettleItem.GetText(5).SetText(FloroRanchModel.Instance.GetCoinText(totalCoin), true);
					long maxDayCoin = data.MaxDayCoin;
					floroRanchDungeonSettleItem.GetText(7).SetText(FloroRanchModel.Instance.GetCoinText(maxDayCoin), true);
					floroRanchDungeonSettleItem.GetText(9).SetText(data.TechNum.ToString(), true);
					_003CcardData_003E5__2 = FloroRanchModel.Instance.GetFloroRanchCardData(data.ChampionConfigId);
					val2 = floroRanchDungeonSettleItem.SetSpineAssetByPath(_003CcardData_003E5__2.GetSpineAtlas(), _003CcardData_003E5__2.GetSpineData(), floroRanchDungeonSettleItem.GetSpine(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				floroRanchDungeonSettleItem.GetSpine(0).SetAnimation(0, "idle", true);
				floroRanchDungeonSettleItem.GetText(1).ShowTextNew(_003CcardData_003E5__2.GetName());
				long championTotalCoinNum = data.ChampionTotalCoinNum;
				floroRanchDungeonSettleItem.GetText(2).SetText(FloroRanchModel.Instance.GetCoinText(championTotalCoinNum), true);
				floroRanchDungeonSettleItem.GetItem(11).SetUIActive(data.Reward.Count > 0);
				val2 = floroRanchDungeonSettleItem.RewardLayout.RefreshByDataAsync((IReadOnlyList<FloroRanchSubInsSettleReward>)data.Reward);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0267;
				IL_0267:
				val.GetResult();
				floroRanchDungeonSettleItem.GetItem(4).SetUIActive(data.IsNewMaxDays);
				floroRanchDungeonSettleItem.GetItem(6).SetUIActive(data.IsNewMaxCoin);
				floroRanchDungeonSettleItem.GetItem(10).SetUIActive(data.AllowedTechUp);
				string forceSettleTextKey = data.ForceSettleTextKey;
				if (!string.IsNullOrEmpty(forceSettleTextKey))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId(forceSettleTextKey);
				}
				FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					bool flag = currentActivityData.ActivityDataType == EFloroRanchActivityDataType.Weekly;
					floroRanchDungeonSettleItem.GetItem(13).SetUIActive(flag);
					floroRanchDungeonSettleItem.GetItem(8).SetUIActive(!flag);
					if (flag)
					{
						int curWeeklyScoreNum = data.CurWeeklyScoreNum;
						int rewardWeeklyScoreNum = data.RewardWeeklyScoreNum;
						if (curWeeklyScoreNum + rewardWeeklyScoreNum >= WeeklyChallengeModel.Instance.WeeklyMaxScore)
						{
							floroRanchDungeonSettleItem.GetText(14).ShowTextNew("WeeklyFarm_ScoreMax");
						}
						else
						{
							floroRanchDungeonSettleItem.GetText(14).SetText($"{curWeeklyScoreNum + rewardWeeklyScoreNum}/{WeeklyChallengeModel.Instance.WeeklyMaxScore.ToString()}", true);
						}
					}
					((UUIItem)floroRanchDungeonSettleItem.GetText(15)).SetUIActive(!data.IsUnlimited && data.EnableUnlimitedMode && currentActivityData.ActivityDataType == EFloroRanchActivityDataType.Weekly);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcardData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcardData_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GenericLayout<FloroRanchDungeonSettleRewardItem, FloroRanchSubInsSettleReward> RewardLayout;

	private FloroRanchPlaySettleData? SettleData;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		OnAddEventListener();
		RewardLayout = new GenericLayout<FloroRanchDungeonSettleRewardItem, FloroRanchSubInsSettleReward>((UUILayoutBase)(object)GetHorizontalLayout(12), CreateRewardItem);
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnAnimEvent);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnAnimEvent));
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__8))]
	public UniTask RefreshAsync(FloroRanchPlaySettleData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAnimEvent(string param)
	{
		if (param == EFloroRanchAnimEvent.TagShow.ToString())
		{
			if (SettleData.IsNewMaxDays)
			{
				new LevelSequencePlayer(GetItem(4)).PlayLevelSequenceByName("Start");
			}
			if (SettleData.IsNewMaxCoin)
			{
				new LevelSequencePlayer(GetItem(6)).PlayLevelSequenceByName("Start");
			}
			if (SettleData.AllowedTechUp)
			{
				new LevelSequencePlayer(GetItem(10)).PlayLevelSequenceByName("Start");
			}
		}
	}

	private FloroRanchDungeonSettleRewardItem CreateRewardItem()
	{
		return new FloroRanchDungeonSettleRewardItem();
	}
}
