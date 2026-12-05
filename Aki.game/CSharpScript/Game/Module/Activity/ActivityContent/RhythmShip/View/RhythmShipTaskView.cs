using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipTaskView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipTaskView _003C_003E4__this;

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
			RhythmShipTaskView CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals11.GetItem(0);
					CS_0024_003C_003E8__locals11.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals11.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals11.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals11.CloseMe();
				});
				CS_0024_003C_003E8__locals11.TaskScrollView = new GenericScrollViewNew<RhythmShipTaskItem, int>(CS_0024_003C_003E8__locals11.GetScrollViewWithScrollbar(3), () => new RhythmShipTaskItem());
				UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals11.GetLoopScrollViewComponent(1);
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(2)).GetOwner();
				CS_0024_003C_003E8__locals11.TaskTabScrollView = new LoopScrollView<RhythmShipTaskTabItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new RhythmShipTaskTabItem
				{
					OnClickToggleCallBack = CS_0024_003C_003E8__locals11.OnClickTaskTab
				});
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

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<RhythmShipTaskItem, int>? TaskScrollView;

	private LoopScrollView<RhythmShipTaskTabItem, int>? TaskTabScrollView;

	private readonly Dictionary<int, List<int>> TaskTabMap = new Dictionary<int, List<int>>();

	private UUIExtendToggle? CurrentSelectToggle;

	private int CurrentTabId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRhythmShipTaskRefresh, (Action)OnRhythmShipTaskRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRhythmShipTaskRefresh, (Action)OnRhythmShipTaskRefresh);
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<int> rhythmShipTaskIdByTypeAndActivityId = RhythmShipConfig.Instance.GetRhythmShipTaskIdByTypeAndActivityId(0, RhythmShipModel.Instance.ActivityId);
		int num = 0;
		foreach (int item in rhythmShipTaskIdByTypeAndActivityId)
		{
			Nullable rhythmShipTaskById = RhythmShipConfig.Instance.GetRhythmShipTaskById(item);
			int? num2;
			if (!rhythmShipTaskById.HasValue)
			{
				num2 = null;
			}
			else
			{
				RhythmTask valueOrDefault = rhythmShipTaskById.GetValueOrDefault();
				num2 = valueOrDefault.TaskTab;
			}
			int? num3 = num2;
			if (num3.HasValue && num3.Value != 0)
			{
				if (num == 0)
				{
					num = num3.Value;
				}
				if (!TaskTabMap.TryGetValue(num3.Value, out List<int> value))
				{
					value = new List<int>();
				}
				value.Add(item);
				TaskTabMap[num3.Value] = value;
			}
		}
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData != null)
		{
			TaskTabScrollView?.RefreshByData(activityData.TaskTabList, keepContentPosition: true, () =>
			{
				TaskTabScrollView.SelectGridProxy(0);
			}, playGridAnim: true);
		}
	}

	private void OnClickTaskTab(int tabId, UUIExtendToggle toggle)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentTabId != tabId)
		{
			CurrentTabId = tabId;
			UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
			if (currentSelectToggle != null)
			{
				currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentSelectToggle = toggle;
			RefreshTaskScrollView();
		}
	}

	private void RefreshTaskScrollView()
	{
		TaskTabMap.TryGetValue(CurrentTabId, out List<int> value);
		value = value ?? new List<int>();
		List<int> data = RhythmShipModel.Instance.SortTaskItem(value);
		TaskScrollView?.RefreshByData(data, null, playGridAnim: true);
	}

	private void OnRhythmShipTaskRefresh()
	{
		RefreshTaskScrollView();
	}
}
