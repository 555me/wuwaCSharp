using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewNoviceJourney : ActivitySubViewBase
{
	private class EComponents
	{
		public const int LevelText = 0;

		public const int RemainTimeText = 1;

		public const int Layout = 2;

		public const int GridItem = 3;

		public const int TitleText = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewNoviceJourney _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewNoviceJourney activitySubViewNoviceJourney = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					NewbieCourse[] noticeJourneyConfigList = ActivityNoviceJourneyConfig.Instance.GetNoticeJourneyConfigList();
					List<int> list = new List<int>();
					NewbieCourse[] array = noticeJourneyConfigList;
					for (int i = 0; i < array.Length; i++)
					{
						NewbieCourse val = array[i];
						list.Add(val.Id);
					}
					UUILayoutBase? layoutBase = activitySubViewNoviceJourney.GetLayoutBase(2);
					Func<NoviceJourneyItem> gridProxyCreateFunction = activitySubViewNoviceJourney.InitItem;
					AActor owner = ((UActorComponent)activitySubViewNoviceJourney.GetItem(3)).GetOwner();
					activitySubViewNoviceJourney.Layout = new GenericLayout<NoviceJourneyItem, NewbieCourse>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val2 = activitySubViewNoviceJourney.Layout.RefreshByDataAsync(noticeJourneyConfigList);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	private GenericLayout<NoviceJourneyItem, NewbieCourse>? Layout;

	private UUIText? RemainTime;

	private bool IsRemainTimeActive = true;

	private ActivityNoviceJourneyData? ActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILayoutBase));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityData = ActivityBaseData as ActivityNoviceJourneyData;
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

	private NoviceJourneyItem InitItem()
	{
		NoviceJourneyItem noviceJourneyItem = new NoviceJourneyItem();
		noviceJourneyItem.SetActivityData(ActivityData);
		return noviceJourneyItem;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.NoticeJourneyReceive, OnNoticeJourneyReceive);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.NoticeJourneyReceive, OnNoticeJourneyReceive);
	}

	private void OnNoticeJourneyReceive(int level)
	{
		Layout.GetLayoutItemByKey(level).RefreshCurrentState();
	}

	protected override void OnStart()
	{
		RemainTime = GetText(1);
		IsRemainTimeActive = ActivityData.EndShowTime != 0;
		((UUIItem)RemainTime).SetUIActive(ActivityData.EndShowTime != 0);
		int? playerLevel = PlayerInfoModel.Instance.GetPlayerLevel();
		GetText(0).SetText(playerLevel.ToString(), true);
		GetText(4).SetText(ActivityData.GetTitle(), true);
	}

	protected override void OnBeforeShow()
	{
		SetRemainTimeText();
	}

	protected override void OnBeforeDestroy()
	{
		foreach (NoviceJourneyItem layoutItem in Layout.GetLayoutItemList())
		{
			AddChild(layoutItem);
		}
	}

	private void SetRemainTimeActive(bool isActive)
	{
		if (IsRemainTimeActive != isActive)
		{
			IsRemainTimeActive = isActive;
			((UUIItem)RemainTime).SetUIActive(isActive);
		}
	}

	private void SetRemainTimeText()
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		SetRemainTimeActive(flag);
		if (flag)
		{
			RemainTime.SetText(text, true);
		}
	}

	protected override void OnTimer(float gap)
	{
		SetRemainTimeText();
	}
}
