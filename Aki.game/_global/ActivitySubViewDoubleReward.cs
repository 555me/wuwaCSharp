using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewDoubleReward : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int TxtNum = 2;

		public const int BtnJump = 3;

		public const int ItemDoubleTip = 4;

		public const int ItemLockTip = 5;

		public const int TxtLockTip = 6;

		public const int ButtonLock = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewDoubleReward _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewDoubleReward activitySubViewDoubleReward = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activitySubViewDoubleReward.GetItem(0);
					activitySubViewDoubleReward.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = activitySubViewDoubleReward.GetItem(1);
					activitySubViewDoubleReward.DescriptionComponent = new ActivityDescriptionTypeA();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						activitySubViewDoubleReward.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						activitySubViewDoubleReward.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	protected ActivityDoubleRewardData? ActivityData { get; set; }

	private ActivityTitleTypeA? TitleComponent { get; set; }

	private ActivityDescriptionTypeA? DescriptionComponent { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickJump));
		num++;
		span2[num] = (7, new Action(OnClickLock));
		BtnBindInfo = list2;
	}

	protected override void OnSetData()
	{
		ActivityData = ActivityBaseData as ActivityDoubleRewardData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityData.LocalConfig;
		if (localConfig.HasValue)
		{
			Activity value = localConfig.Value;
			bool flag = !StringUtils.IsEmpty(value.DescTheme);
			TitleComponent.SetActivityBaseData(ActivityData);
			TitleComponent.SetTitleByText(ActivityData.GetTitle());
			TitleComponent.SetSubTitleVisible(flag);
			if (flag)
			{
				ActivityTitleTypeA? titleComponent = TitleComponent;
				value = localConfig.Value;
				titleComponent.SetSubTitleByTextId(value.DescTheme);
			}
			value = localConfig.Value;
			string desc = value.Desc;
			DescriptionComponent.SetContentByTextId(desc);
			OnRefreshView();
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	protected override void OnRefreshView()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		(string, int, int) numTxtAndParam = ActivityData.GetNumTxtAndParam();
		bool flag = ActivityData.IsUnLock();
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag && FunctionModel.Instance.IsOpen(10023004));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), numTxtAndParam.Item1, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { numTxtAndParam.Item2, numTxtAndParam.Item3 }));
		GetItem(4).SetUIActive(flag);
		GetItem(5).SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(!flag);
		if (!flag)
		{
			string currentLockConditionText = GetCurrentLockConditionText();
			LguiUtil.Instance.SetLocalTextNew(GetText(6), currentLockConditionText);
		}
		RefreshTimerText();
		ActivityData.ReadDailyRedDot();
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void OnClickJump()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivityData.JumpToDungeon();
		});
	}

	private void OnClickLock()
	{
		ActivityController.Instance.OpenActivityConditionView(ActivityData.Id);
	}
}
