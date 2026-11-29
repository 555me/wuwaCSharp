using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.ActivityListPanel;

public class ActivityListPanel : WorldMapSecondaryUi
{
	public static class EChildType
	{
		public const int Caption = 0;

		public const int ActivityScroller = 1;

		public const int ActivityItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityListPanel activityListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityListPanel.ScrollView = new GenericScrollViewNew<ActivityListItem, ActivityListPanelItemData>(activityListPanel.GetScrollViewWithScrollbar(1), () => new ActivityListItem());
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						activityListPanel.ScrollView.RefreshByDataAsync(activityListPanel.GetActivityDataList(), playGridAnim: true),
						activityListPanel.PopupCaption.CreateThenShowByActorAsync(((UActorComponent)activityListPanel.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private readonly PopupCaptionItem PopupCaption = new PopupCaptionItem();

	private GenericScrollViewNew<ActivityListItem, ActivityListPanelItemData>? ScrollView;

	private TimerHandle? TimerId;

	public override string GetResourceId()
	{
		return "UiView_CyclesActivitiesAssistant";
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PopupCaption.SetCloseCallBack(Close);
		PopupCaption.SetHelpBtnActive(state: false);
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (TimerId == null)
		{
			TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)UpdateTimeInterval, 1000f, 1f, (Stat)null, (string)null, true);
		}
		RefreshActivityList();
	}

	protected override void OnBeforeHide()
	{
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
	}

	private List<ActivityListPanelItemData> GetActivityDataList()
	{
		List<ActivityListPanelItemData> list = new List<ActivityListPanelItemData>();
		foreach (IActivityListItemData activityListDatum in WorldMapModel.Instance.ActivityListData)
		{
			list.Add(new ActivityListPanelItemData
			{
				Data = activityListDatum,
				OnClickCb = RefreshActivityList
			});
		}
		return list;
	}

	private void RefreshActivityList()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		WorldMapModel.Instance.UpdateActivityListItemData(needSort: false);
		if (ScrollView != null)
		{
			UniTaskExtensions.Forget(ScrollView.RefreshByDataAsync(GetActivityDataList()));
		}
	}

	private void UpdateTimeInterval(float delta)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		foreach (IActivityListItemData activityListDatum in WorldMapModel.Instance.ActivityListData)
		{
			activityListDatum.OnLeftTimeRefreshCb?.Invoke(activityListDatum);
		}
		bool flag = false;
		foreach (IActivityListItemData activityListDatum2 in WorldMapModel.Instance.ActivityListData)
		{
			if (activityListDatum2.LeftTime <= 0.0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			WorldMapModel.Instance.UpdateActivityListItemData();
			if (ScrollView != null)
			{
				UniTaskExtensions.Forget(ScrollView.RefreshByDataAsync(GetActivityDataList()));
			}
		}
		else
		{
			ScrollView?.GetScrollItemList().ForEach((ActivityListItem item) =>
			{
				item.RefreshInfo();
			});
		}
	}
}
