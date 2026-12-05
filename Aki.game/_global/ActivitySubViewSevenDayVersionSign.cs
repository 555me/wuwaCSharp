using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewSevenDayVersionSign : ActivitySubViewBase
{
	private class EVersionSignComponents
	{
		public const int TitleItem = 0;

		public const int Item1 = 1;

		public const int Item2 = 2;

		public const int Item3 = 3;

		public const int Item4 = 4;

		public const int Item5 = 5;

		public const int Item6 = 6;

		public const int Item7 = 7;

		public const int Content = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewSevenDayVersionSign _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewSevenDayVersionSign activitySubViewSevenDayVersionSign = _003C_003E4__this;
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
						goto IL_01d1;
					}
					UUIItem item = activitySubViewSevenDayVersionSign.GetItem(0);
					activitySubViewSevenDayVersionSign.TitleComponent = new ActivityTitleTypeA();
					val2 = activitySubViewSevenDayVersionSign.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				activitySubViewSevenDayVersionSign.ItemList = new SignRewardItemBase[7];
				int[] array = new int[7] { 1, 2, 3, 4, 5, 6, 7 };
				List<UniTask> list = new List<UniTask>();
				for (int i = 0; i < array.Length; i++)
				{
					int name = array[i];
					UUIItem item2 = activitySubViewSevenDayVersionSign.GetItem(name);
					VersionSignRewardItem versionSignRewardItem = new VersionSignRewardItem();
					activitySubViewSevenDayVersionSign.ItemList[i] = versionSignRewardItem;
					versionSignRewardItem.OnClickToGet = activitySubViewSevenDayVersionSign.OnClickToGetReward;
					list.Add(versionSignRewardItem.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
				}
				UUIItem item3 = activitySubViewSevenDayVersionSign.GetItem(8);
				Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(activitySubViewSevenDayVersionSign.ActivitySignData.Id);
				if (activitySignById.HasValue)
				{
					UiResourceConfig instance = UiResourceConfig.Instance;
					ActivitySign value = activitySignById.Value;
					string resourcePath = instance.GetResourcePath(value.PrefabResource);
					list.Add(UniTask<AActor>.op_Implicit(activitySubViewSevenDayVersionSign.LoadPrefabAsync(resourcePath, item3)));
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_01d1;
				IL_01d1:
				val.GetResult();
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

	private const int SIGN_DAY_COUNT = 7;

	private ActivityTitleTypeA TitleComponent;

	protected SignRewardItemBase[] ItemList;

	protected ActivitySevenDaySignData? ActivitySignData;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivitySignData = ActivityBaseData as ActivitySevenDaySignData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TitleComponent.SetActivityBaseData(ActivitySignData);
		TitleComponent.SetTitleByText(ActivitySignData.GetTitle());
	}

	protected override void OnRefreshView()
	{
		RefreshReward();
	}

	private void RefreshReward()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 7; i++)
		{
			OneItemConfig[] rewardByDay = ActivitySignData.GetRewardByDay(i);
			Nullable rewardStateByDay = ActivitySignData.GetRewardStateByDay(i);
			if (rewardStateByDay.HasValue && rewardByDay != null && rewardByDay.Length != 0)
			{
				ItemList[i]?.RefreshByData(rewardByDay[0], rewardStateByDay.Value, i);
			}
		}
	}

	protected override void OnTimer(float gap)
	{
		var (isShow, timeText, _) = GetTimeVisibleAndRemainTime();
		RefreshTimerText(isShow, timeText);
	}

	public void RefreshTimerText(bool isShow, string timeText)
	{
		TitleComponent.SetTimeTextVisible(isShow);
		if (isShow)
		{
			TitleComponent.SetTimeTextByText(timeText);
		}
	}

	private bool IsRewardCanGet(int day)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		return (int)ActivitySignData.GetRewardStateByDay(day).GetValueOrDefault() == 1;
	}

	private void OnClickToGetReward(int index)
	{
		if (IsRewardCanGet(index))
		{
			ActivitySevenDaySignController.Instance.GetRewardByDay(ActivitySignData.Id, index);
		}
	}
}
