using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineTimeLinePanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayShowAnimAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineTimeLinePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineTimeLinePanel questMultiLineTimeLinePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				UUIItem? rootItem = questMultiLineTimeLinePanel.RootItem;
				if (rootItem != null)
				{
					rootItem.SetUIActive(true);
				}
				if (questMultiLineTimeLinePanel.SequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = questMultiLineTimeLinePanel.SequencePlayer.PlaySequenceAsync("Start", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShowAnimAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTimeLine_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineTimeLinePanel _003C_003E4__this;

		public List<QuestMultiLineTimePointData> timePointDataArray;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineTimeLinePanel questMultiLineTimeLinePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questMultiLineTimeLinePanel.TimePointDataArray = timePointDataArray;
					questMultiLineTimeLinePanel.ShowTimePointDataArray = QuestMultiLineUtils.GetUnlockTimePointData(questMultiLineTimeLinePanel.TimePointDataArray);
					if (questMultiLineTimeLinePanel.ScrollView == null)
					{
						goto IL_009d;
					}
					UniTask val = questMultiLineTimeLinePanel.ScrollView.RefreshByDataAsync(questMultiLineTimeLinePanel.ShowTimePointDataArray);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTimeLine_003Ed__13>(ref val2, ref this);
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
				goto IL_009d;
				IL_009d:
				questMultiLineTimeLinePanel.AdjustTimeLineWidth();
				questMultiLineTimeLinePanel.RefreshLeftRightBtnState();
				questMultiLineTimeLinePanel.RefreshSideRedDotIndicator();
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

	private List<QuestMultiLineTimePointData>? TimePointDataArray;

	private List<QuestMultiLineTimePointData>? ShowTimePointDataArray;

	private Action<QuestMultiLineTimePointData>? TimePointFunction;

	private int CurTimePointIndex;

	private GenericScrollViewNew<QuestMultiLineTimePointItem, QuestMultiLineTimePointData>? ScrollView;

	private UUIItem? LeftRedDotIndicator;

	private UUIItem? RightRedDotIndicator;

	private LevelSequencePlayer? SequencePlayer;

	private float SvTimeLineMaxWidth;

	private float RootMaxWidth;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickLeft)),
			(4, new Action(OnClickRight))
		};
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<QuestMultiLineTimePointItem, QuestMultiLineTimePointData>(GetScrollViewWithScrollbar(0), () =>
		{
			QuestMultiLineTimePointItem questMultiLineTimePointItem = new QuestMultiLineTimePointItem();
			questMultiLineTimePointItem.SetFunction(OnClickTimePoint);
			return questMultiLineTimePointItem;
		});
		LeftRedDotIndicator = GetItem(6);
		RightRedDotIndicator = GetItem(7);
		UUIItem? leftRedDotIndicator = LeftRedDotIndicator;
		if (leftRedDotIndicator != null)
		{
			leftRedDotIndicator.SetUIActive(false);
		}
		UUIItem? rightRedDotIndicator = RightRedDotIndicator;
		if (rightRedDotIndicator != null)
		{
			rightRedDotIndicator.SetUIActive(false);
		}
		ScrollView.BindScrollValueChange(OnScrollValueChange);
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		UUIItem svTimeLineRootItem = GetSvTimeLineRootItem();
		if (svTimeLineRootItem != null)
		{
			SvTimeLineMaxWidth = svTimeLineRootItem.GetWidth();
		}
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			RootMaxWidth = rootItem.GetWidth();
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	[AsyncStateMachine(typeof(_003CRefreshTimeLine_003Ed__13))]
	public UniTask RefreshTimeLine(List<QuestMultiLineTimePointData> timePointDataArray)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTimeLine_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.timePointDataArray = timePointDataArray;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTimeLine_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AdjustTimeLineWidth()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem svTimeLineRootItem = GetSvTimeLineRootItem();
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(1);
		UUIItem rootItem = GetRootItem();
		List<QuestMultiLineTimePointData> showTimePointDataArray = ShowTimePointDataArray;
		UUIItem val = ScrollView?.GetItemByIndex(0);
		if (svTimeLineRootItem == null || horizontalLayout == null || rootItem == null || showTimePointDataArray == null || val == null || SvTimeLineMaxWidth <= 0f)
		{
			return;
		}
		int count = showTimePointDataArray.Count;
		if (count != 0)
		{
			float width = val.GetWidth();
			float spacing = horizontalLayout.GetSpacing();
			FMargin padding = horizontalLayout.GetPadding();
			float num = (float)count * width + (float)(count - 1) * spacing + padding.Left + padding.Right;
			if (num <= SvTimeLineMaxWidth)
			{
				float num2 = SvTimeLineMaxWidth - num;
				svTimeLineRootItem.SetWidth(num);
				rootItem.SetWidth(RootMaxWidth - num2);
			}
			else
			{
				svTimeLineRootItem.SetWidth(SvTimeLineMaxWidth);
				rootItem.SetWidth(RootMaxWidth);
			}
		}
	}

	private UUIItem? GetSvTimeLineRootItem()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)scrollViewWithScrollbar).GetOwner();
			obj = ((owner != null) ? owner.K2_GetRootComponent() : null);
		}
		return (UUIItem?)((obj is UUIItem) ? obj : null);
	}

	public void RefreshLeftRightBtnState()
	{
		List<QuestMultiLineTimePointData> list = ShowTimePointDataArray ?? new List<QuestMultiLineTimePointData>();
		bool flag = CurTimePointIndex <= 0;
		int num = CurTimePointIndex + 1;
		bool selfInteractive = ((num >= 0 && num < list.Count) ? list[num] : null)?.IsUnLock ?? false;
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(!flag);
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(selfInteractive);
	}

	public void SetTimePointFunction(Action<QuestMultiLineTimePointData> timePointFunction)
	{
		TimePointFunction = timePointFunction;
	}

	public bool SelectTimePoint(QuestMultiLineTimePointData timePoint)
	{
		if (!timePoint.IsUnLock)
		{
			return false;
		}
		if (ShowTimePointDataArray == null || ShowTimePointDataArray.Count == 0 || ScrollView == null)
		{
			return false;
		}
		int num = ShowTimePointDataArray.IndexOf(timePoint);
		if (num < 0)
		{
			return false;
		}
		CurTimePointIndex = num;
		ScrollView.SelectGridProxy(CurTimePointIndex);
		RefreshLeftRightBtnState();
		RefreshSideRedDotIndicator();
		return true;
	}

	public void ScrollTimePointToViewportCenter(QuestMultiLineTimePointData timePoint)
	{
		if (ShowTimePointDataArray == null || ShowTimePointDataArray.Count == 0 || ScrollView == null)
		{
			return;
		}
		int num = ShowTimePointDataArray.IndexOf(timePoint);
		if (num >= 0)
		{
			UUIItem val = ScrollView.GetScrollItemByIndex(num)?.GetRootItem();
			if (val != null)
			{
				ScrollView.LateScrollTo(val);
			}
		}
	}

	public UUIItem? GetGuideTimePointUiItem(int showIndex)
	{
		List<QuestMultiLineTimePointData> showTimePointDataArray = ShowTimePointDataArray;
		if (showTimePointDataArray == null || showTimePointDataArray.Count == 0 || ScrollView == null)
		{
			return null;
		}
		if (showIndex < 0 || showIndex >= showTimePointDataArray.Count)
		{
			return null;
		}
		UUIItem val = ScrollView.GetScrollItemByIndex(showIndex)?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		ScrollView.LateScrollTo(val);
		return val;
	}

	private void OnClickLeft()
	{
		int num = CurTimePointIndex - 1;
		QuestMultiLineTimePointData questMultiLineTimePointData = ShowTimePointDataArray[num];
		if (questMultiLineTimePointData != null && questMultiLineTimePointData.IsUnLock)
		{
			CurTimePointIndex = num;
			ScrollView.ScrollTo(ScrollView.GetScrollItemByIndex(CurTimePointIndex).GetRootItem());
			ScrollView.SelectGridProxy(CurTimePointIndex);
			TimePointFunction?.Invoke(ShowTimePointDataArray[CurTimePointIndex]);
			RefreshLeftRightBtnState();
		}
	}

	private void OnClickRight()
	{
		int num = CurTimePointIndex + 1;
		QuestMultiLineTimePointData questMultiLineTimePointData = ShowTimePointDataArray[num];
		if (questMultiLineTimePointData != null && questMultiLineTimePointData.IsUnLock)
		{
			CurTimePointIndex = num;
			ScrollView.ScrollTo(ScrollView.GetScrollItemByIndex(CurTimePointIndex).GetRootItem());
			ScrollView.SelectGridProxy(CurTimePointIndex);
			TimePointFunction?.Invoke(ShowTimePointDataArray[CurTimePointIndex]);
			RefreshLeftRightBtnState();
		}
	}

	public void OnClickTimePoint(QuestMultiLineTimePointData timePoint)
	{
		if (SelectTimePoint(timePoint))
		{
			TimePointFunction?.Invoke(timePoint);
		}
	}

	private void OnScrollValueChange(FVector2D _)
	{
		RefreshSideRedDotIndicator();
	}

	private void RefreshSideRedDotIndicator()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I4
		if (ScrollView == null)
		{
			return;
		}
		List<QuestMultiLineTimePointData> list = ShowTimePointDataArray ?? new List<QuestMultiLineTimePointData>();
		UUIItem val = null;
		UUIItem val2 = null;
		QuestMultiLineModel instance = QuestMultiLineModel.Instance;
		for (int i = 0; i < list.Count; i++)
		{
			QuestMultiLineTimePointData questMultiLineTimePointData = list[i];
			if (!questMultiLineTimePointData.IsUnLock || instance == null || !instance.GetTimePointRedDot(questMultiLineTimePointData.Id))
			{
				continue;
			}
			UUIItem itemByIndex = ScrollView.GetItemByIndex(i);
			if (itemByIndex != null)
			{
				if (val == null)
				{
					val = itemByIndex;
				}
				val2 = itemByIndex;
			}
		}
		bool uIActive = false;
		bool uIActive2 = false;
		if (val != null)
		{
			uIActive = (int)ScrollView.IsItemFullyOutOfViewport(val, 0.1f) == 1;
		}
		if (val2 != null)
		{
			uIActive2 = (int)ScrollView.IsItemInViewport(val2, 0.1f) == 2;
		}
		UUIItem? leftRedDotIndicator = LeftRedDotIndicator;
		if (leftRedDotIndicator != null)
		{
			leftRedDotIndicator.SetUIActive(uIActive2);
		}
		UUIItem? rightRedDotIndicator = RightRedDotIndicator;
		if (rightRedDotIndicator != null)
		{
			rightRedDotIndicator.SetUIActive(uIActive);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayShowAnimAsync_003Ed__26))]
	public UniTask PlayShowAnimAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayShowAnimAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayShowAnimAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
