using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewPhantomCollect : ActivitySubViewBase
{
	private class EActivitySubViewPhantomCollect
	{
		public const int TitleItem = 0;

		public const int PhantomCollectItem1 = 1;

		public const int PhantomCollectItem2 = 2;

		public const int PhantomCollectItem3 = 3;

		public const int PhantomCollectItem4 = 4;

		public const int PhantomCollectItem5 = 5;

		public const int VerticalLayout = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewPhantomCollect _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewPhantomCollect activitySubViewPhantomCollect = _003C_003E4__this;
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
						goto IL_015c;
					}
					activitySubViewPhantomCollect.TaskGenericLayout = new GenericLayout<ActivitySubViewPhantomCollectTaskItem, PhantomCollectReward>((UUILayoutBase)(object)activitySubViewPhantomCollect.GetVerticalLayout(6), activitySubViewPhantomCollect.CreateGrid);
					UUIItem item = activitySubViewPhantomCollect.GetItem(0);
					activitySubViewPhantomCollect.TitleComponent = new ActivityTitleTypeA();
					val2 = activitySubViewPhantomCollect.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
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
				List<UniTask> list = new List<UniTask>();
				for (int i = 0; i < 5; i++)
				{
					UUIItem item2 = activitySubViewPhantomCollect.GetItem(1 + i);
					ActivitySubViewPhantomCollectMonsterItem activitySubViewPhantomCollectMonsterItem = new ActivitySubViewPhantomCollectMonsterItem();
					list.Add(activitySubViewPhantomCollectMonsterItem.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					activitySubViewPhantomCollect.MonsterItemList.Add(activitySubViewPhantomCollectMonsterItem);
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_015c;
				IL_015c:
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

	public GenericLayout<ActivitySubViewPhantomCollectTaskItem, PhantomCollectReward>? TaskGenericLayout;

	public ActivityPhantomCollectData? ActivityData;

	public ActivityTitleTypeA? TitleComponent;

	public List<ActivitySubViewPhantomCollectMonsterItem> MonsterItemList = new List<ActivitySubViewPhantomCollectMonsterItem>();

	private readonly Func<ActivitySubViewPhantomCollectTaskItem> CreateGrid = () => new ActivitySubViewPhantomCollectTaskItem();

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (6, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomCollectUpdate, (Delegate)new Action<PhantomCollectRewardType>(OnPhantomCollectUpdate));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomCollectUpdate, (Delegate)new Action<PhantomCollectRewardType>(OnPhantomCollectUpdate));
	}

	private void OnPhantomCollectUpdate(PhantomCollectRewardType reawrdType)
	{
		RefreshTaskLayout();
	}

	protected override void OnSetData()
	{
		ActivityData = (ActivityPhantomCollectData)ActivityBaseData;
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

	protected override void OnStart()
	{
		ActivityData = ActivityPhantomCollectController.Instance.GetCurrentActivityDataById();
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		RefreshTaskLayout();
		RefreshMonster();
	}

	public void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	public void RefreshTaskLayout()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ActivityPhantomCollectData currentActivityDataById = ActivityPhantomCollectController.Instance.GetCurrentActivityDataById();
		TaskGenericLayout.RefreshByDataAsync(currentActivityDataById?.PhantomCollectRewardList ?? new PhantomCollectReward[0]);
	}

	public void RefreshMonster()
	{
		int[] collectPhantomList = ActivityData.GetCollectPhantomList();
		for (int i = 0; i < 5; i++)
		{
			MonsterItemList[i].Refresh(collectPhantomList[i]);
		}
	}
}
