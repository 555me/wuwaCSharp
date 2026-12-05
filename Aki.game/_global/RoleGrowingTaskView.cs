using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleGrowingTaskView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int TxtName = 1;

		public const int TxtProgress = 2;

		public const int LabelFinish = 3;

		public const int TaskParent = 4;

		public const int BtnPre = 5;

		public const int BtnNext = 6;

		public const int PageDotLayout = 7;

		public const int SpriteIcon = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleGrowingTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleGrowingTaskView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013a;
				}
				if (CS_0024_003C_003E8__locals17.OpenParam is object[] array && array.Length >= 2)
				{
					ActivityLongShanData activityLongShanData = array[0] as ActivityLongShanData;
					int num2 = (int)array[1];
					if (activityLongShanData != null && num2 != 0)
					{
						CS_0024_003C_003E8__locals17.ActivityBaseData = activityLongShanData;
						CS_0024_003C_003E8__locals17.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals17.GetItem(0));
						CS_0024_003C_003E8__locals17.CaptionItem.SetCloseCallBack(() =>
						{
							CS_0024_003C_003E8__locals17.CloseMe();
						});
						CS_0024_003C_003E8__locals17.CaptionItem.SetTitle(CS_0024_003C_003E8__locals17.ActivityBaseData.GetTitle());
						int[] stageIds = CS_0024_003C_003E8__locals17.ActivityBaseData.StageIds;
						CS_0024_003C_003E8__locals17.CurrentIndex = Array.IndexOf(stageIds, num2);
						CS_0024_003C_003E8__locals17.PageDotLayout = new GenericLayout<PageDot<int>, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals17.GetHorizontalLayout(7), CS_0024_003C_003E8__locals17.InitPageDot);
						UniTask val2 = CS_0024_003C_003E8__locals17.PageDotLayout.RefreshByDataAsync(stageIds);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_013a;
					}
				}
				goto end_IL_000e;
				IL_013a:
				val.GetResult();
				CS_0024_003C_003E8__locals17.TaskScroll = new GenericScrollViewNew<LongShanTaskItem, LongShanTaskInfo>(CS_0024_003C_003E8__locals17.GetScrollViewWithScrollbar(4), CS_0024_003C_003E8__locals17.CreateTaskItem);
				end_IL_000e:;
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

	protected ActivityLongShanData? ActivityBaseData;

	protected int CurrentIndex;

	protected PopupCaptionItem? CaptionItem;

	protected GenericLayout<PageDot<int>, int>? PageDotLayout;

	protected GenericScrollViewNew<LongShanTaskItem, LongShanTaskInfo>? TaskScroll;

	public RoleGrowingTaskView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickPre));
		num++;
		span2[num] = (6, new Action(OnClickNext));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		ActivityController.Instance.CheckIsActivityClose(null, ActivityBaseData.Id);
		RefreshView(CurrentIndex);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.LongShanUpdate, (Action)RefreshTasks);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LongShanUpdate, (Action)RefreshTasks);
	}

	protected void RefreshView(int newIndex)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		PageDotLayout.GetLayoutItemByIndex(CurrentIndex).UpdateShow(show: false);
		CurrentIndex = newIndex;
		PageDotLayout.GetLayoutItemByIndex(CurrentIndex).UpdateShow(show: true);
		int num = ActivityBaseData.StageIds[CurrentIndex];
		LongShanStage value = ConfigLongShanStageById.GetConfig(num, true).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.TitleDetail);
		SetSpriteByPath(value.Picture, GetSprite(8), setSize: false);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(CurrentIndex > 0);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(CurrentIndex < ActivityBaseData.StageIds.Length - 1);
		RefreshTasks();
		ActivityBaseData.SaveNewStageFlag(num);
	}

	private void RefreshTasks()
	{
		ActivityLongShanData activity = ActivityBaseData;
		int id = activity.StageIds[CurrentIndex];
		int progress = activity.GetProgress(id);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "LongShanStage_ProgressPercentage", new _003C_003Ez__ReadOnlySingleElementList<object>(progress));
		List<LongShanTaskInfo> list = new List<LongShanTaskInfo>((IEnumerable<LongShanTaskInfo>)activity.GetStageInfoById(id).Tasks);
		list.Sort((LongShanTaskInfo task1, LongShanTaskInfo task2) => activity.TaskSort(task1, task2));
		TaskScroll.RefreshByData(list, null, playGridAnim: true);
	}

	private LongShanTaskItem CreateTaskItem()
	{
		return new LongShanTaskItem();
	}

	private PageDot<int> InitPageDot()
	{
		return new PageDot<int>();
	}

	private void OnClickPre()
	{
		RefreshView(CurrentIndex - 1);
	}

	private void OnClickNext()
	{
		int num = ActivityBaseData.StageIds[CurrentIndex + 1];
		if (ActivityBaseData.GetStageInfoById(num) != null)
		{
			RefreshView(CurrentIndex + 1);
		}
		else
		{
			ActivityLongShanController.Instance.ShowUnlockTip(num);
		}
	}
}
