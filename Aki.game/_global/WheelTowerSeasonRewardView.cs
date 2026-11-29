using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerSeasonRewardView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonRewardView wheelTowerSeasonRewardView = _003C_003E4__this;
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
						goto IL_020b;
					}
					wheelTowerSeasonRewardView.ActivityData = WheelTowerModel.Instance.ActivityData;
					wheelTowerSeasonRewardView.SeasonId = wheelTowerSeasonRewardView.ActivityData.SeasonId;
					wheelTowerSeasonRewardView.CaptionItem = new PopupCaptionItem();
					wheelTowerSeasonRewardView.RewardInfoPanel = new WheelTowerSeasonRewardInfoPanel();
					wheelTowerSeasonRewardView.TaskLoopScroll = new MultiTemplateScrollView(wheelTowerSeasonRewardView.GetMultiTemplateScrollViewComponent(3));
					wheelTowerSeasonRewardView.ScoreProgressItem = new WheelTowerSeasonScoreProgressItem();
					wheelTowerSeasonRewardView.MedalEntryItem = new WheelTowerSeasonMedalEntryItem();
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						wheelTowerSeasonRewardView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonRewardView.GetItem(0)).GetOwner()),
						wheelTowerSeasonRewardView.RewardInfoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonRewardView.GetItem(2)).GetOwner()),
						wheelTowerSeasonRewardView.ScoreProgressItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonRewardView.GetItem(4)).GetOwner()),
						wheelTowerSeasonRewardView.MedalEntryItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonRewardView.GetItem(10)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				wheelTowerSeasonRewardView.CaptionItem.SetCloseCallBack(wheelTowerSeasonRewardView.OnClickClose);
				wheelTowerSeasonRewardView.RewardInfoPanel.PlaySwitchTween = wheelTowerSeasonRewardView.PlaySwitchTween;
				wheelTowerSeasonRewardView.ScoreProgressItem.OnClickToGet = wheelTowerSeasonRewardView.OnClickGetProgressReward;
				WheelTowerModel.Instance.ActivityData.RecordReadSeasonReward();
				val2 = WheelTowerController.Instance.RequestSeasonTaskProgress();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_020b;
				IL_020b:
				val.GetResult();
				wheelTowerSeasonRewardView.RefreshInfo();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private WheelTowerData? ActivityData;

	private PopupCaptionItem? CaptionItem;

	private WheelTowerSeasonRewardInfoPanel? RewardInfoPanel;

	private MultiTemplateScrollView? TaskLoopScroll;

	private WheelTowerSeasonScoreProgressItem? ScoreProgressItem;

	private WheelTowerSeasonMedalEntryItem? MedalEntryItem;

	private int SeasonId;

	private int TaskGridCount;

	public WheelTowerSeasonRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		if (TaskGridCount <= 0 || TaskLoopScroll == null)
		{
			return;
		}
		for (int i = 0; i < TaskGridCount; i++)
		{
			ISyncGridProxy proxyByGridIndex = TaskLoopScroll.GetProxyByGridIndex(i);
			if (!(proxyByGridIndex is WheelTowerSeasonTaskItem wheelTowerSeasonTaskItem))
			{
				if (proxyByGridIndex is WheelTowerSeasonTaskCategoryItem wheelTowerSeasonTaskCategoryItem)
				{
					wheelTowerSeasonTaskCategoryItem.OnTick();
				}
			}
			else
			{
				wheelTowerSeasonTaskItem.OnTick();
			}
		}
	}

	private List<IWheelTowerSeasonScoreData> GetSeasonScoreDataList()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		int seasonScoreItemId = WheelTowerConfig.Instance.GetSeasonScoreItemId(SeasonId);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(seasonScoreItemId);
		IReadOnlyList<NewTowerSeasonSAward> readOnlyList = WheelTowerConfig.Instance.GetSeasonScoreRewardConfigList(SeasonId) ?? Array.Empty<NewTowerSeasonSAward>();
		List<IWheelTowerSeasonScoreData> list = new List<IWheelTowerSeasonScoreData>();
		int num;
		if (readOnlyList.Count <= 0)
		{
			num = 0;
		}
		else
		{
			NewTowerSeasonSAward val = readOnlyList[readOnlyList.Count - 1];
			num = val.Score;
		}
		int totalScore = num;
		int prevScore = 0;
		foreach (NewTowerSeasonSAward item in readOnlyList)
		{
			NewTowerSeasonSAward current = item;
			list.Add(new WheelTowerSeasonScoreData
			{
				Score = current.Score,
				PrevScore = prevScore,
				TotalScore = totalScore,
				CurScore = itemCountByConfigId,
				IsReceived = ActivityData.IsSeasonScoreRewardReceived(current.Id),
				DropId = current.DropId,
				MotorPreviewId = current.MotorPreviewId,
				WeaponPreviewId = current.WeaponPreviewId,
				PreviewIcon = current.PreviewIcon
			});
			prevScore = current.Score;
		}
		return list;
	}

	private void RefreshInfo()
	{
		RefreshTitle();
		RefreshDesc();
		RefreshRewardInfo();
		RefreshTaskScroll();
		RefreshProgressItem();
		RefreshMedalEntry();
	}

	private void RefreshTitle()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(SeasonId);
		if (seasonConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(5);
			NewTowerSeason value = seasonConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value = seasonConfig.Value;
			instance2.SetLocalTextNew(text2, "WheelTower_SeasonReward_EndVersion", new _003C_003Ez__ReadOnlySingleElementList<object>(value.EndVersionId));
			value = seasonConfig.Value;
			SetTextureByPath(value.SmallIcon, GetTexture(6));
			value = seasonConfig.Value;
			SetTextureByPath(value.VersionIconMain, GetTexture(7));
		}
	}

	private void RefreshDesc()
	{
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void RefreshRewardInfo()
	{
		RewardInfoPanel?.RefreshDataList(GetSeasonScoreDataList());
	}

	private void RefreshTaskScroll()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityTaskData> list = NoLinq.OrderByThenByToList<ActivityTaskData, EActivityTaskState, int>((IEnumerable<ActivityTaskData>)(ActivityData?.GetSeasonTaskList() ?? new List<ActivityTaskData>()), (Func<ActivityTaskData, EActivityTaskState>)((ActivityTaskData task) => task.Status), (Func<ActivityTaskData, int>)((ActivityTaskData task) =>
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			Nullable seasonTaskRewardConfig2 = WheelTowerConfig.Instance.GetSeasonTaskRewardConfig(task.Id);
			if (!seasonTaskRewardConfig2.HasValue)
			{
				return task.Id;
			}
			NewTowerSeasonAward value2 = seasonTaskRewardConfig2.Value;
			return value2.Index;
		}));
		List<ActivityTaskData> list2 = new List<ActivityTaskData>();
		List<ActivityTaskData> list3 = new List<ActivityTaskData>();
		foreach (ActivityTaskData item in list)
		{
			Nullable seasonTaskRewardConfig = WheelTowerConfig.Instance.GetSeasonTaskRewardConfig(item.Id);
			if (seasonTaskRewardConfig.HasValue)
			{
				NewTowerSeasonAward value = seasonTaskRewardConfig.Value;
				if (value.CycleId > 0)
				{
					list2.Add(item);
				}
				else
				{
					list3.Add(item);
				}
			}
		}
		List<IMultiTemplateGridData> list4 = new List<IMultiTemplateGridData>();
		if (list2.Count > 0)
		{
			list4.Add(new _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__CategoryGridData(ETaskCategory.Cycle));
			foreach (ActivityTaskData item2 in list2)
			{
				list4.Add(new _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__TaskGridData(item2, OnClickGetTaskReward));
			}
		}
		if (list3.Count > 0)
		{
			list4.Add(new _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__CategoryGridData(ETaskCategory.Challenge));
			foreach (ActivityTaskData item3 in list3)
			{
				list4.Add(new _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__TaskGridData(item3, OnClickGetTaskReward));
			}
		}
		TaskLoopScroll?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list4));
		TaskGridCount = list4.Count;
	}

	private void RefreshProgressItem()
	{
		int seasonScoreItemId = WheelTowerConfig.Instance.GetSeasonScoreItemId(SeasonId);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(seasonScoreItemId);
		ScoreProgressItem?.Refresh(itemCountByConfigId, GetSeasonScoreDataList());
	}

	private void RefreshMedalEntry()
	{
		MedalEntryItem?.Refresh(SeasonId);
	}

	private void PlaySwitchTween()
	{
		UiViewSequence?.StopSequenceByKey("Switch");
		UiViewSequence?.PlaySequence("Switch");
	}

	private void OnClickGetTaskReward()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(WheelTowerController.Instance.RequestSeasonTaskReceive(), (Action)(() =>
		{
			RefreshTaskScroll();
			RefreshProgressItem();
		}));
	}

	private void OnClickGetProgressReward()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(WheelTowerController.Instance.RequestSeasonScoreReceive(), (Action)(() =>
		{
			RefreshRewardInfo();
			RefreshProgressItem();
		}));
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
