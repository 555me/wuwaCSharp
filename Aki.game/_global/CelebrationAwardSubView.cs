using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CelebrationAwardSubView : ActivitySubViewBase
{
	private class EComponentDefine
	{
		public const int TitleItem = 0;

		public const int RewardBtnA = 1;

		public const int RewardBtnB = 2;

		public const int DesText = 3;

		public const int TimeText = 4;

		public const int AllTimeText = 5;

		public const int GetItem = 6;

		public const int GetBtn = 7;

		public const int GetText = 8;

		public const int RewardItemA = 9;

		public const int RewardItemB = 10;

		public const int BgSpine = 11;

		public const int GetItemSpine = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CelebrationAwardSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CelebrationAwardSubView celebrationAwardSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = celebrationAwardSubView.GetItem(0);
					celebrationAwardSubView.TitleComponent = new ActivityTitleTypeA();
					list.Add(celebrationAwardSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					celebrationAwardSubView.RewardGirdA = new SmallItemGrid();
					list.Add(celebrationAwardSubView.RewardGirdA.CreateThenShowByActorAsync(((UActorComponent)celebrationAwardSubView.GetItem(9)).GetOwner()));
					celebrationAwardSubView.RewardGirdA.BindOnExtendToggleClicked(celebrationAwardSubView.OnRewardItemClick);
					celebrationAwardSubView.RewardGirdB = new SmallItemGrid();
					list.Add(celebrationAwardSubView.RewardGirdB.CreateThenShowByActorAsync(((UActorComponent)celebrationAwardSubView.GetItem(10)).GetOwner()));
					celebrationAwardSubView.RewardGirdB.BindOnExtendToggleClicked(celebrationAwardSubView.OnRewardItemClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	protected ActivityTimePointRewardData? ActivityTimePointRewardData;

	private ActivityTitleTypeA? TitleComponent;

	private SmallItemGrid? RewardGirdA;

	private SmallItemGrid? RewardGirdB;

	private bool IsFirstPlayIdle;

	private bool HaveShowStart;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (12, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickRewardAllBtn));
		BtnBindInfo = list2;
	}

	protected override void OnSetData()
	{
		ActivityTimePointRewardData = ActivityBaseData as ActivityTimePointRewardData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnStart()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityTimePointRewardData.LocalConfig;
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		RefreshTimeTitle();
		object obj;
		Activity val;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj = val.DescTheme;
		}
		bool flag = !StringUtils.IsEmpty((string)obj);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			ActivityTitleTypeA? titleComponent = TitleComponent;
			val = localConfig.Value;
			titleComponent.SetSubTitleByTextId(val.DescTheme);
		}
		GetSpine(11).SetAnimation(0, "start", false).AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? _) =>
		{
			GetSpine(11).SetAnimation(0, "idle", true);
		}));
		RefreshRewardItem();
		RefreshRewardState();
	}

	protected override void OnBeforeShow()
	{
		if (HaveShowStart)
		{
			PlaySubViewSequence("ShowView");
			return;
		}
		PlaySubViewSequence("Start1");
		HaveShowStart = true;
	}

	private void RefreshRewardItem()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		TimePointRewardActivity value = ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(rewardDataList[0].Id).Value;
		List<PropSmallItemGrid> list = new List<PropSmallItemGrid>();
		for (int i = 0; i < value.RewardItemLength; i++)
		{
			DicIntInt value2 = value.RewardItem(i).Value;
			int key = value2.Key;
			value2 = value.RewardItem(i).Value;
			int value3 = value2.Value;
			TItem tItem = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value3
			};
			PropSmallItemGrid item = new PropSmallItemGrid
			{
				Data = tItem,
				ItemConfigId = tItem.ItemData.ItemId,
				BottomText = tItem.Count.ToString(),
				IsLockVisible = (rewardDataList[0].RewardState == ETimePointRewardState.Lock),
				IsReceivedVisible = (rewardDataList[0].RewardState == ETimePointRewardState.UnlockAndClaimed)
			};
			list.Add(item);
		}
		RewardGirdA.Apply(list[0]);
		RewardGirdA.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		RewardGirdB.Apply(list[1]);
		RewardGirdB.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
	}

	private void RefreshRewardState()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		bool flag = rewardDataList[0].RewardState == ETimePointRewardState.Lock;
		((UUIItem)GetText(4)).SetUIActive(flag);
		((UUIItem)GetText(5)).SetUIActive(flag);
		((UUIItem)GetText(3)).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		if (flag)
		{
			double num = (double)rewardDataList[0].RewardTime - TimeUtil.Instance.GetServerTimeStamp();
			SetTimeText(num);
			if (num <= 1.0)
			{
				rewardDataList[0].HasUnlock = true;
			}
			return;
		}
		bool flag2 = rewardDataList[0].RewardState == ETimePointRewardState.UnlockAndUnClaimed;
		((UUIItem)GetText(8)).SetUIActive(!flag2);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(flag2);
		if (!IsFirstPlayIdle)
		{
			GetSpine(12).SetAnimation(0, "start", false).AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? _) =>
			{
				GetSpine(12).SetAnimation(0, "idle", true);
			}));
			IsFirstPlayIdle = true;
		}
	}

	private void OnClickRewardAllBtn()
	{
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		if (rewardDataList[0].RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			ActivityTimePointRewardController.Instance.GetRewardById(ActivityTimePointRewardData.Id, rewardDataList[0].Id);
		}
	}

	private void OnRewardItemClick(MediumItemGridExtendCallback callbackParameter)
	{
		ItemController.Instance.OpenItemTipsByItemId(((TItem)callbackParameter.Data).ItemData.ItemId);
	}

	private void SetTimeText(double leftTime)
	{
		double num = leftTime * TimeUtil.Instance.Millisecond;
		if (num >= 86400.0)
		{
			double num2 = num / TimeUtil.Instance.Hour;
			double num3 = Math.Floor(num2 / TimeUtil.Instance.OneDayHourCount);
			double value = Math.Ceiling(num2 - num3 * TimeUtil.Instance.OneDayHourCount);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "CelebrationAwardLeftTimeDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color=#f39233>{num3}</color>",
				$"<color=#f39233>{value}</color>"
			}));
		}
		else if (num >= 3600.0)
		{
			double num4 = num / TimeUtil.Instance.Minute;
			double num5 = Math.Floor(num4 / TimeUtil.Instance.Minute);
			double value2 = Math.Ceiling(num4 - num5 * TimeUtil.Instance.Minute);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "CelebrationAwardLeftTimeHour", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color=#f39233>{num5}</color>",
				$"<color=#f39233>{value2}</color>"
			}));
		}
		else if (num >= 60.0)
		{
			double num6 = Math.Floor(num / TimeUtil.Instance.Minute);
			double value3 = Math.Ceiling(num - num6 * TimeUtil.Instance.Minute);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "CelebrationAwardLeftTimeSecond", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color=#f39233>{num6}</color>",
				$"<color=#f39233>{value3}</color>"
			}));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "CelebrationAwardLeftTimeLessSecond", new _003C_003Ez__ReadOnlySingleElementList<object>($"<color=#f39233>{Math.Max(Math.Floor(num), 1.0)}</color>"));
		}
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (ActivityBaseData.Id == id)
		{
			RefreshRewardItem();
			RefreshRewardState();
		}
	}

	private void RefreshTimeTitle()
	{
		var (flag, timeTextByText, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityTimePointRewardData);
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshRewardState();
		RefreshTimeTitle();
	}
}
