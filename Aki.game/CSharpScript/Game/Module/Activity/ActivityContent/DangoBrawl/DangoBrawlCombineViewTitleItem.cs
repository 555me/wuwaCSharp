using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineViewTitleItem : UiPanelBase
{
	private enum EItemComponents
	{
		TxtTitle,
		ListLoopScroll,
		ListItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineViewTitleItem _003C_003E4__this;

		public DangoBrawlCombineViewTitleData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineViewTitleItem dangoBrawlCombineViewTitleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LguiUtil.Instance.SetLocalTextNew(dangoBrawlCombineViewTitleItem.GetText(0), data.Title);
					dangoBrawlCombineViewTitleItem.ApplyLoopScrollHeight(data);
					UniTask val = dangoBrawlCombineViewTitleItem.ListLoopScroll.RefreshByDataAsync(data.RowDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__9>(ref val2, ref this);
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

	private LoopScrollView<DangoBrawlCombineViewListItem, DangoBrawlCombineViewListItemData>? ListLoopScroll;

	private float OriginalScrollHeight;

	private bool HasOriginalScrollHeight;

	public Action<DangoBrawlCombineRowData>? OnCombineClick;

	public Action<int, UUIItem?>? OnGridClick;

	public Func<int, bool>? IsGridSelected;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ListLoopScroll = new LoopScrollView<DangoBrawlCombineViewListItem, DangoBrawlCombineViewListItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateListItem, isAsync: true);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__9))]
	public UniTask RefreshAsync(DangoBrawlCombineViewTitleData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetFirstNavigationItem()
	{
		if (ListLoopScroll == null)
		{
			return null;
		}
		ListLoopScroll.ScrollToGridIndex(0, playGridAnim: false);
		return ListLoopScroll.UnsafeGetGridProxy(0)?.GetRootItem();
	}

	public void RefreshGridSelection()
	{
		if (ListLoopScroll == null)
		{
			return;
		}
		int displayGridStartIndex = ListLoopScroll.GetDisplayGridStartIndex();
		int displayGridNum = ListLoopScroll.GetDisplayGridNum();
		if (displayGridStartIndex >= 0 && displayGridNum > 0)
		{
			for (int i = displayGridStartIndex; i < displayGridStartIndex + displayGridNum; i++)
			{
				ListLoopScroll.UnsafeGetGridProxy(i)?.RefreshGridSelection();
			}
		}
	}

	private void ApplyLoopScrollHeight(DangoBrawlCombineViewTitleData data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		UUIItem val = ((loopScrollViewComponent != null) ? ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get() : null);
		if (val != null)
		{
			if (!HasOriginalScrollHeight)
			{
				OriginalScrollHeight = val.GetHeight();
				HasOriginalScrollHeight = true;
			}
			int count = data.RowDataList.Count;
			int loopItemInterval = data.LoopItemInterval;
			int loopLimitNum = data.LoopLimitNum;
			bool flag = loopLimitNum > 0 && count > loopLimitNum;
			float num = OriginalScrollHeight * (float)count + (float)((count - 1) * loopItemInterval);
			val.SetHeight(flag ? ((float)data.LoopMaxHeight) : num);
		}
	}

	private DangoBrawlCombineViewListItem CreateListItem()
	{
		return new DangoBrawlCombineViewListItem
		{
			OnCombineClick = OnCombineClick,
			OnGridClick = OnGridClick,
			IsGridSelected = IsGridSelected
		};
	}
}
