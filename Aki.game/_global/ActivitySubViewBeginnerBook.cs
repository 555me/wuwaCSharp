using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewBeginnerBook : ActivitySubViewBase
{
	private class EChildType
	{
		public const int TitleText = 0;

		public const int RemainTimeText = 1;

		public const int TargetLayout = 2;

		public const int LayouetItem = 3;

		public const int FemaleItem = 4;

		public const int MaleItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowSelfAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewBeginnerBook _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewBeginnerBook activitySubViewBeginnerBook = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = (ActivityManager.GetActivityController(activitySubViewBeginnerBook.ActivityData.Type) as ActivityBeginnerBookController).NewJourneyRequest();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowSelfAsync_003Ed__8>(ref val2, ref this);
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

	private UUIText? RemainTime;

	private bool IsRemainTimeActive = true;

	private ActivityBeginnerBookData? ActivityData;

	private GenericLayout<ActivityBeginnerTargetItem, int>? TargetLayout;

	private readonly Func<ActivityBeginnerTargetItem> InitItem = () => new ActivityBeginnerTargetItem();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityData = ActivityBaseData as ActivityBeginnerBookData;
	}

	protected override void OnStart()
	{
		GetText(0).SetText(ActivityData.GetTitle(), true);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(2);
		Func<ActivityBeginnerTargetItem> initItem = InitItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		TargetLayout = new GenericLayout<ActivityBeginnerTargetItem, int>((UUILayoutBase)(object)verticalLayout, initItem, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		RemainTime = GetText(1);
		IsRemainTimeActive = ActivityData.EndShowTime != 0;
		((UUIItem)RemainTime).SetUIActive(ActivityData.EndShowTime != 0);
		SetRemainTimeText();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowSelfAsync_003Ed__8))]
	protected override UniTask OnBeforeShowSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowSelfAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowSelfAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		TargetLayout?.RefreshByData(ActivityData.AllBeginnerTargetList, () =>
		{
			List<ActivityBeginnerTargetItem> list = TargetLayout?.GetLayoutItemList();
			ActivityBeginnerBookData activityBeginnerBookData = ActivityBaseData as ActivityBeginnerBookData;
			foreach (ActivityBeginnerTargetItem item in list)
			{
				item.SetEnableJump(activityBeginnerBookData.GetEnableJump(item.DataId));
				item.SetFinish(activityBeginnerBookData.GetFinishState(item.DataId));
			}
		});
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
