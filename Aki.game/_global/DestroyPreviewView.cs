using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DestroyPreviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EDestroyPreviewNode
	{
		LoopScrollViewLeft,
		LoopScrollViewRight,
		ItemGrid,
		TextNone,
		ButtonLeft,
		ButtonRight
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DestroyPreviewView _003C_003E4__this;

		private ItemViewDefine.IDestroyPreviewData _003Cdata_003E5__2;

		private UUILoopScrollViewComponent _003CleftScrollView_003E5__3;

		private UUILoopScrollViewComponent _003CrightScrollView_003E5__4;

		private bool _003CisEmpty_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DestroyPreviewView CS_0024_003C_003E8__locals25 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00de;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020f;
				}
				_003Cdata_003E5__2 = CS_0024_003C_003E8__locals25.OpenParam as ItemViewDefine.IDestroyPreviewData;
				UniTask val2;
				if (_003Cdata_003E5__2 != null)
				{
					_003CleftScrollView_003E5__3 = CS_0024_003C_003E8__locals25.GetLoopScrollViewComponent(0);
					UUILoopScrollViewComponent scrollView = _003CleftScrollView_003E5__3;
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals25.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals25.OriginScrollView = new LoopScrollView<DestroyPreviewGrid, TItem>(scrollView, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals25.CreateItemGrid);
					val2 = CS_0024_003C_003E8__locals25.OriginScrollView.RefreshByDataAsync(_003Cdata_003E5__2.OriginList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00de;
				}
				goto end_IL_000e;
				IL_020f:
				val.GetResult();
				CS_0024_003C_003E8__locals25.ReSizeLoopScrollView(_003Cdata_003E5__2.ResultList.Count, _003CrightScrollView_003E5__4);
				goto IL_0232;
				IL_00de:
				val.GetResult();
				CS_0024_003C_003E8__locals25.ReSizeLoopScrollView(_003Cdata_003E5__2.OriginList.Count, _003CleftScrollView_003E5__3);
				CS_0024_003C_003E8__locals25.DestroyItemList = _003Cdata_003E5__2.OriginList;
				_003CrightScrollView_003E5__4 = CS_0024_003C_003E8__locals25.GetLoopScrollViewComponent(1);
				UUILoopScrollViewComponent scrollView2 = _003CrightScrollView_003E5__4;
				AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals25.GetItem(2)).GetOwner();
				CS_0024_003C_003E8__locals25.ResultScrollView = new LoopScrollView<DestroyPreviewGrid, TItem>(scrollView2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), CS_0024_003C_003E8__locals25.CreateItemGrid);
				_003CisEmpty_003E5__5 = _003Cdata_003E5__2.ResultList.Count == 0;
				((UUIItem)CS_0024_003C_003E8__locals25.GetText(3)).SetUIActive(_003CisEmpty_003E5__5);
				((ULGUIBehaviour)_003CrightScrollView_003E5__4).RootUIComp.Get().SetUIActive(!_003CisEmpty_003E5__5);
				if (!_003CisEmpty_003E5__5)
				{
					val2 = CS_0024_003C_003E8__locals25.ResultScrollView.RefreshByDataAsync(_003Cdata_003E5__2.ResultList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_020f;
				}
				goto IL_0232;
				IL_0232:
				CS_0024_003C_003E8__locals25.HasResultItem = !_003CisEmpty_003E5__5;
				CS_0024_003C_003E8__locals25.ButtonLeft = new ButtonItem(CS_0024_003C_003E8__locals25.GetItem(4));
				CS_0024_003C_003E8__locals25.ButtonLeft.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals25.CloseMe();
				});
				CS_0024_003C_003E8__locals25.ButtonRight = new ButtonItem(CS_0024_003C_003E8__locals25.GetItem(5));
				CS_0024_003C_003E8__locals25.ButtonRight.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals25.RequestDecomposeItem();
					CS_0024_003C_003E8__locals25.CloseMe();
				});
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003CleftScrollView_003E5__3 = null;
				_003CrightScrollView_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
			_003CleftScrollView_003E5__3 = null;
			_003CrightScrollView_003E5__4 = null;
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

	private LoopScrollView<DestroyPreviewGrid, TItem>? OriginScrollView;

	private LoopScrollView<DestroyPreviewGrid, TItem>? ResultScrollView;

	private List<TItem> DestroyItemList = new List<TItem>();

	private ButtonItem? ButtonLeft;

	private ButtonItem? ButtonRight;

	private bool HasResultItem;

	private const int GRID_SIZE = 210;

	private const int GRID_NORMAL_WIDTH_SIZE = 630;

	private const int GRID_NORMAL_HEIGHT_SIZE = 525;

	private readonly (int, int)[] layoutSize = new (int, int)[7]
	{
		(630, 525),
		(210, 210),
		(420, 210),
		(630, 210),
		(630, 420),
		(630, 420),
		(630, 420)
	};

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		if (HasResultItem)
		{
			UiViewSequence.PlaySequence("Notice");
		}
	}

	private DestroyPreviewGrid CreateItemGrid()
	{
		return new DestroyPreviewGrid();
	}

	private void ReSizeLoopScrollView(int itemCount, UUILoopScrollViewComponent loopScrollView)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int num = 630;
		int num2 = 525;
		if (itemCount < layoutSize.Length)
		{
			num = layoutSize[itemCount].Item1;
			num2 = layoutSize[itemCount].Item2;
		}
		((ULGUIBehaviour)loopScrollView).RootUIComp.Get().SetWidth((float)num);
		((ULGUIBehaviour)loopScrollView).RootUIComp.Get().SetHeight((float)num2);
	}

	private void RequestDecomposeItem()
	{
		List<DecomposeItemInfo> list = new List<DecomposeItemInfo>();
		foreach (TItem destroyItem in DestroyItemList)
		{
			DecomposeItemInfo val = DecomposeItemInfo.Create();
			val.ItemId = destroyItem.ItemData.ItemId;
			val.IncrId = destroyItem.ItemData.IncId;
			val.Count = destroyItem.Count;
			list.Add(val);
		}
		InventoryController.Instance.ItemDestructRequest(list.ToArray());
	}
}
