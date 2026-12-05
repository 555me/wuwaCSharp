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

public class LongShanView : UiViewBase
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

		public const int TxtTime = 8;

		public const int TexPicture = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LongShanView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LongShanView longShanView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0157;
				}
				if (longShanView.OpenParam is object[] array && array.Length >= 2 && array[0] is ActivityLongShanData activityBaseData && array[1] is int value)
				{
					longShanView.ActivityBaseData = activityBaseData;
					longShanView.CaptionItem = new PopupCaptionItem(longShanView.GetItem(0));
					longShanView.CaptionItem.SetHelpCallBack(longShanView.OpenHelpView);
					longShanView.CaptionItem.SetCloseCallBack(longShanView.CloseView);
					longShanView.CaptionItem.SetTitle(longShanView.ActivityBaseData.GetTitle());
					int[] stageIds = longShanView.ActivityBaseData.StageIds;
					longShanView.CurrentIndex = Array.IndexOf(stageIds, value);
					longShanView.PageDotLayout = new GenericLayout<PageDot<int>, int>((UUILayoutBase)(object)longShanView.GetHorizontalLayout(7), longShanView.InitPageDot);
					UniTask val2 = longShanView.PageDotLayout.RefreshByDataAsync(stageIds);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0157;
				}
				goto end_IL_000e;
				IL_0157:
				val.GetResult();
				longShanView.TaskScroll = new GenericScrollViewNew<LongShanTaskItem, LongShanTaskInfo>(longShanView.GetScrollViewWithScrollbar(4), longShanView.CreateTaskItem);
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

	protected ActivityLongShanData ActivityBaseData;

	private TimerHandle? RefreshTimer;

	private int CurrentIndex;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<PageDot<int>, int>? PageDotLayout;

	private GenericScrollViewNew<LongShanTaskItem, LongShanTaskInfo>? TaskScroll;

	public LongShanView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUITexture));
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.LongShanUpdate, (Action)RefreshTasks);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LongShanUpdate, (Action)RefreshTasks);
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		RefreshView(CurrentIndex);
		OnTimerRefresh(0f);
	}

	protected override void OnBeforeHide()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private void OnTimerRefresh(float _)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivityBaseData.CheckIfInOpenTime())
		{
			CloseMe();
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max((double)ActivityBaseData.EndOpenTime - serverTime, 1.0);
		(ETimeType, ETimeType) timeTypeData = GetTimeTypeData(num);
		string item = TimeUtil.Instance.GetCountDownDataFormat2(num, timeTypeData.Item1, timeTypeData.Item2).CountDownText ?? "";
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "ActivityRemainingTime", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
	}

	private (ETimeType, ETimeType) GetTimeTypeData(double remainTime)
	{
		if (remainTime > 86400.0)
		{
			return ((ETimeType)3, (ETimeType)2);
		}
		if (remainTime > 3600.0)
		{
			return ((ETimeType)2, (ETimeType)1);
		}
		if (remainTime > 60.0)
		{
			return ((ETimeType)1, (ETimeType)0);
		}
		return ((ETimeType)0, (ETimeType)0);
	}

	private LongShanTaskItem CreateTaskItem()
	{
		return new LongShanTaskItem();
	}

	private PageDot<int> InitPageDot()
	{
		return new PageDot<int>();
	}

	public void RefreshView(int newIndex)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		PageDotLayout.GetLayoutItemByIndex(CurrentIndex).UpdateShow(show: false);
		CurrentIndex = newIndex;
		PageDotLayout.GetLayoutItemByIndex(CurrentIndex).UpdateShow(show: true);
		int num = ActivityBaseData.StageIds[CurrentIndex];
		ActivityBaseData.SaveNewStageFlag(num);
		LongShanStage value = ConfigLongShanStageById.GetConfig(num, true).Value;
		SetTextureByPath(value.Picture, GetTexture(9));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.TitleDetail);
		RefreshTasks();
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(CurrentIndex > 0);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(CurrentIndex < ActivityBaseData.StageIds.Length - 1);
	}

	private int TaskSort(LongShanTaskInfo a, LongShanTaskInfo b)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (a.IsTaken != b.IsTaken)
		{
			if (!a.IsTaken)
			{
				return -1;
			}
			return 1;
		}
		if (a.IsFinished != b.IsFinished)
		{
			if (!a.IsFinished)
			{
				return 1;
			}
			return -1;
		}
		LongShanTask value = ConfigLongShanTaskById.GetConfig(a.Id, true).Value;
		int sortId = value.SortId;
		value = ConfigLongShanTaskById.GetConfig(b.Id, true).Value;
		int sortId2 = value.SortId;
		if (sortId != sortId2)
		{
			return sortId - sortId2;
		}
		return a.Id - b.Id;
	}

	private void RefreshTasks()
	{
		int id = ActivityBaseData.StageIds[CurrentIndex];
		int progress = ActivityBaseData.GetProgress(id);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "LongShanStage_ProgressPercentage", new _003C_003Ez__ReadOnlySingleElementList<object>(progress));
		List<LongShanTaskInfo> list = new List<LongShanTaskInfo>((IEnumerable<LongShanTaskInfo>)ActivityBaseData.GetStageInfoById(id).Tasks);
		list.Sort(TaskSort);
		TaskScroll?.RefreshByData(list, null, playGridAnim: true);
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

	private void OpenHelpView()
	{
		int helpId = ActivityBaseData.GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void CloseView()
	{
		CloseMe();
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(ActivityBaseData.Id))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
			confirmBoxDataNew.FunctionMap[1] = ConfirmCallback;
			confirmBoxDataNew.FunctionMap[0] = ConfirmCallback;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		void ConfirmCallback()
		{
			CloseMe();
		}
	}
}
