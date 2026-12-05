using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class ActivitySpring25SubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int ActivityTitleItem = 0;

		public const int ActivityDescItem = 1;

		public const int ActivityRewardItem = 2;

		public const int ActivityFunctionItem = 3;

		public const int ProgressText = 4;

		public const int CurrentNumText = 5;

		public const int TotalNumText = 6;

		public const int FemaleTexture = 7;

		public const int MaleTexture = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySpring25SubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySpring25SubView activitySpring25SubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activitySpring25SubView.GetItem(0);
					activitySpring25SubView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = activitySpring25SubView.GetItem(1);
					activitySpring25SubView.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = activitySpring25SubView.GetItem(2);
					activitySpring25SubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = activitySpring25SubView.GetItem(3);
					activitySpring25SubView.FunctionalComponent = new ActivityFunctionalTypeA(activitySpring25SubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						activitySpring25SubView.TitleComponent.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null),
						activitySpring25SubView.DescriptionComponent.CreateThenShowByActorAsync((item2 != null) ? ((UActorComponent)item2).GetOwner() : null),
						activitySpring25SubView.RewardListComponent.CreateThenShowByActorAsync((item3 != null) ? ((UActorComponent)item3).GetOwner() : null),
						activitySpring25SubView.FunctionalComponent.CreateThenShowByActorAsync((item4 != null) ? ((UActorComponent)item4).GetOwner() : null)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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

	private ActivityTitleTypeA TitleComponent { get; set; }

	private ActivityDescriptionTypeA DescriptionComponent { get; set; }

	private ActivityRewardList<CommonItemSmallItemGrid, TItem> RewardListComponent { get; set; }

	private ActivityFunctionalTypeA FunctionalComponent { get; set; }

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
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityBaseData?.LocalConfig;
		Spring25ActivitySubViewData spring25ActivitySubViewData = Spring25Model.Instance.BuildActivitySubViewData();
		TitleComponent?.SetActivityBaseData(ActivityBaseData);
		TitleComponent?.SetTitleByText(ActivityBaseData?.GetTitle());
		ActivityTitleTypeA titleComponent = TitleComponent;
		Activity val2;
		if (titleComponent != null)
		{
			object obj;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				val2 = val.GetValueOrDefault();
				obj = val2.DescTheme;
			}
			titleComponent.SetSubTitleVisible(!StringUtils.IsEmpty((string)obj));
		}
		object obj2;
		if (!val.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			obj2 = val2.DescTheme;
		}
		if (obj2 != null)
		{
			ActivityTitleTypeA titleComponent2 = TitleComponent;
			if (titleComponent2 != null)
			{
				val2 = val.Value;
				titleComponent2.SetSubTitleByTextId(val2.DescTheme);
			}
		}
		RefreshTimerText();
		ActivityDescriptionTypeA descriptionComponent = DescriptionComponent;
		if (descriptionComponent != null)
		{
			object obj3;
			if (!val.HasValue)
			{
				obj3 = null;
			}
			else
			{
				val2 = val.GetValueOrDefault();
				obj3 = val2.Desc;
			}
			descriptionComponent.SetContentVisible(!StringUtils.IsEmpty((string)obj3));
		}
		object obj4;
		if (!val.HasValue)
		{
			obj4 = null;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			obj4 = val2.Desc;
		}
		if (obj4 != null)
		{
			ActivityDescriptionTypeA descriptionComponent2 = DescriptionComponent;
			if (descriptionComponent2 != null)
			{
				val2 = val.Value;
				descriptionComponent2.SetContentByTextId(val2.Desc);
			}
		}
		List<TItem> dataList = ActivityBaseData?.GetPreviewReward();
		RewardListComponent?.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent?.RefreshItemLayout(dataList);
		RewardListComponent?.SetTitleByTextId(spring25ActivitySubViewData.RewardTextId);
		FunctionalComponent?.FunctionButton?.SetFunction(HandleOnClickConfirm);
		FunctionalComponent?.FunctionButton?.SetLocalTextNew(spring25ActivitySubViewData.ButtonTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), spring25ActivitySubViewData.ProgressTextId);
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(spring25ActivitySubViewData.Current, true);
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), spring25ActivitySubViewData.TotalTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(spring25ActivitySubViewData.TotalTextArg));
		UUITexture? texture = GetTexture(8);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(spring25ActivitySubViewData.IsMale);
		}
		UUITexture? texture2 = GetTexture(7);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!spring25ActivitySubViewData.IsMale);
		}
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		FunctionalComponent?.FunctionButton?.BindRedDot(ERedDotName.Spring25Enter);
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		FunctionalComponent?.FunctionButton?.UnBindGivenUid(0);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.Spring25InviteDone, (Action)HandleSpring25InviteDone);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.Spring25InviteDone, (Action)HandleSpring25InviteDone);
	}

	protected override void OnTimer(float delta)
	{
		RefreshTimerText();
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent?.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent?.SetTimeTextByText(timeTextByText);
		}
	}

	private void HandleOnClickConfirm()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivitySpring25Controller.Instance.HandleConfirmClickInActivitySubView();
		});
	}

	private void HandleSpring25InviteDone()
	{
		Spring25ActivitySubViewData spring25ActivitySubViewData = Spring25Model.Instance.BuildActivitySubViewData();
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(spring25ActivitySubViewData.Current, true);
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), spring25ActivitySubViewData.TotalTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(spring25ActivitySubViewData.TotalTextArg));
	}
}
