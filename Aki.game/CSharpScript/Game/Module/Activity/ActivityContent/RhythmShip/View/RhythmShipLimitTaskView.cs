using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipLimitTaskView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipLimitTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipLimitTaskView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals7.GetItem(0);
					CS_0024_003C_003E8__locals7.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals7.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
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
				CS_0024_003C_003E8__locals7.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals7.CloseMe();
				});
				CS_0024_003C_003E8__locals7.TaskScrollView = new GenericScrollViewNew<RhythmShipTaskItem, int>(CS_0024_003C_003E8__locals7.GetScrollViewWithScrollbar(4), () => new RhythmShipTaskItem());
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

	private const int REFRESH_TIME = 500;

	private const int REWARD_BUSINESS_CARD_ID = 80065017;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<RhythmShipTaskItem, int>? TaskScrollView;

	private string TitleRemainTimeText = "";

	private float RefreshTime;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnLookBtnClick)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRhythmShipTaskRefresh, (Action)OnRhythmShipTaskRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRhythmShipTaskRefresh, (Action)OnRhythmShipTaskRefresh);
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

	protected override void OnTick(float delta)
	{
		if (RefreshTime > 500f)
		{
			RefreshTimeText();
			RefreshTime = 0f;
		}
		RefreshTime += delta;
	}

	protected override void OnStart()
	{
		TitleRemainTimeText = TextConfig.Instance.GetMultiTextByKey("ActivityRemainingTime") ?? "";
		RefreshTaskScrollView();
		RefreshTimeText();
	}

	private void RefreshTaskScrollView()
	{
		List<int> rhythmShipTaskIdByTypeAndActivityId = RhythmShipConfig.Instance.GetRhythmShipTaskIdByTypeAndActivityId(1, RhythmShipModel.Instance.ActivityId);
		List<int> data = RhythmShipModel.Instance.SortTaskItem(rhythmShipTaskIdByTypeAndActivityId, isLimit: true);
		TaskScrollView?.RefreshByData(data, null, playGridAnim: true);
	}

	private void RefreshTimeText()
	{
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData == null)
		{
			CloseMe();
			return;
		}
		if (!activityData.CheckIfInLimitTime())
		{
			CloseMe();
		}
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(activityData.EndRewardTime, TitleRemainTimeText);
		GetText(3).SetText(remainTimeText ?? "", true);
	}

	private void OnRhythmShipTaskRefresh()
	{
		RefreshTaskScrollView();
	}

	private void OnLookBtnClick()
	{
		ItemController.Instance.OpenItemTipsByItemId(80065017);
	}
}
