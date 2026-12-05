using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DragSortScrollView<TProxy, TData> where TProxy : DragSortGridAbstract<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshByDataAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DragSortScrollView<TProxy, TData> _003C_003E4__this;

		public IReadOnlyList<TData> data;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DragSortScrollView<TProxy, TData> dragSortScrollView = _003C_003E4__this;
			try
			{
				dragSortScrollView.RecycleAll();
				dragSortScrollView.DragDataList.Clear();
				dragSortScrollView.DataList = data;
				for (int i = 0; i < data.Count; i++)
				{
					DragSortGridData item = new DragSortGridData
					{
						Index = i,
						OriginDataIndex = i
					};
					dragSortScrollView.DragDataList.Add(item);
				}
				List<DragSortGridData>.Enumerator enumerator = dragSortScrollView.DragDataList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DragSortGridData current = enumerator.Current;
						current.TargetOffsetY = dragSortScrollView.CalcGridOffsetY(current.Index);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				dragSortScrollView.UpdateItem();
				if (dragSortScrollView.ContentItem.HasValue && ((UnrealObject)dragSortScrollView.ContentItem.Value.Get()).IsValid())
				{
					dragSortScrollView.ContentItem.Value.Get().SetHeight((float)data.Count * (dragSortScrollView.ItemHeight + dragSortScrollView.Spacing) - dragSortScrollView.Spacing);
				}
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

	private UUIScrollViewWithScrollbarComponent? TargetScroll;

	private readonly float Spacing;

	private DragSortGridAbstract<TData>? DragItem;

	private readonly float ItemHeight;

	private readonly float SwapSpeed = MotorcycleMusicPlayerConfig.Instance.GetDragSwapSpeed();

	private readonly double AutoScrollThreshold = 100.0;

	private readonly double MinScrollSpeed = MotorcycleMusicPlayerConfig.Instance.GetDragScrollSpeedRange().Item1;

	private readonly double MaxScrollSpeed = MotorcycleMusicPlayerConfig.Instance.GetDragScrollSpeedRange().Item2;

	private List<TProxy> PoolItemList = new List<TProxy>();

	private List<TProxy> CopyItemList = new List<TProxy>();

	private readonly Dictionary<DragSortGridData, TProxy> CopyItemMap = new Dictionary<DragSortGridData, TProxy>();

	private List<DragSortGridData> DragDataList = new List<DragSortGridData>();

	private UUIItem? TemplateGrid;

	private Func<TProxy>? GridProxyCreateFunction;

	private IReadOnlyList<TData> DataList = new List<TData>();

	private int DragItemBeginIndex;

	public Action<DragSortGridAbstract<TData>>? OnItemPointerDownCallback;

	public Action<DragSortGridAbstract<TData>>? OnItemPointerUpCallback;

	public Nullable ContentItem
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			UUIScrollViewWithScrollbarComponent? targetScroll = TargetScroll;
			if (targetScroll == null)
			{
				return null;
			}
			return ((UUIScrollViewComponent)targetScroll).ContentUIItem;
		}
	}

	public float ScrollWidth
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			UUIScrollViewWithScrollbarComponent? targetScroll = TargetScroll;
			float? num;
			if (targetScroll == null)
			{
				num = null;
			}
			else
			{
				UUIItem val = ((ULGUIBehaviour)targetScroll).RootUIComp.Get();
				num = ((val != null) ? new float?(val.Width) : ((float?)null));
			}
			float? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public float ScrollHeight
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			UUIScrollViewWithScrollbarComponent? targetScroll = TargetScroll;
			float? num;
			if (targetScroll == null)
			{
				num = null;
			}
			else
			{
				UUIItem val = ((ULGUIBehaviour)targetScroll).RootUIComp.Get();
				num = ((val != null) ? new float?(val.Height) : ((float?)null));
			}
			float? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public DragSortScrollView(UUIScrollViewWithScrollbarComponent scrollView, Func<TProxy> gridProxyCreateFunction, AUIBaseActor? gridActor = null)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		TargetScroll = scrollView;
		AUIBaseActor content = ((UUIScrollViewComponent)TargetScroll).GetContent();
		UActorComponent obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass())) : null);
		UUIVerticalLayout val = (UUIVerticalLayout)(object)((obj is UUIVerticalLayout) ? obj : null);
		if (val != null)
		{
			AActor owner = ((UActorComponent)val).GetOwner();
			AUIBaseActor val2 = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
			if (val2 != null)
			{
				val2.OnPreDestroyed.Add((Action<AActor>)OnDestroy);
			}
		}
		if (val != null)
		{
			((ULGUIBehaviour)val).SetEnable(false);
		}
		AUIBaseActor val3 = gridActor;
		if (gridActor == null && val != null)
		{
			UUIItem attachUIChild = ((ULGUIBehaviour)val).RootUIComp.Get().GetAttachUIChild(0);
			AActor obj2 = ((attachUIChild != null) ? ((UActorComponent)attachUIChild).GetOwner() : null);
			val3 = (AUIBaseActor)(object)((obj2 is AUIBaseActor) ? obj2 : null);
		}
		if (val3 != null)
		{
			TemplateGrid = val3.GetUIItem();
			if (TemplateGrid != null)
			{
				TemplateGrid.SetUIActive(false);
			}
			if (val != null)
			{
				Spacing = val.Spacing;
			}
			if (val3.GetUIItem() != null)
			{
				ItemHeight = val3.GetUIItem().Height;
			}
			GridProxyCreateFunction = gridProxyCreateFunction;
			if (scrollView != null)
			{
				((UUIScrollViewComponent)scrollView).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
			}
		}
	}

	private void OnDestroy(AActor aActor)
	{
		for (int i = 0; i < PoolItemList.Count; i++)
		{
			PoolItemList[i].Destroy();
		}
		PoolItemList.Clear();
		for (int j = 0; j < CopyItemList.Count; j++)
		{
			CopyItemList[j].Destroy();
		}
		CopyItemList.Clear();
		if (TargetScroll != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)TargetScroll).OnScrollValueChange).Unbind();
		}
		TargetScroll = null;
		DragItem = null;
		PoolItemList.Clear();
		CopyItemList.Clear();
		CopyItemMap.Clear();
		DataList = new List<TData>();
		DragDataList.Clear();
		TemplateGrid = null;
		GridProxyCreateFunction = null;
		OnItemPointerDownCallback = null;
		OnItemPointerUpCallback = null;
	}

	private void OnScrollValueChange(FVector2D delta)
	{
		if (DragItem != null)
		{
			DragItem.RefreshDragPosition();
			OnDragItemPositionChanged();
		}
		UpdateItem();
	}

	public float CalcGridOffsetY(int index)
	{
		return (float)(-index) * (ItemHeight + Spacing) - ItemHeight * 0.5f;
	}

	public void SetGridIndex(DragSortGridAbstract<TData> item, int index, bool isTween = true)
	{
		if (item.DragData != null)
		{
			item.DragData.Index = index;
			DragSortGridData dragData = item.DragData;
			dragData.TargetOffsetY = CalcGridOffsetY(item.DragData.Index);
			if (isTween)
			{
				dragData.IsTweenMoving = true;
				return;
			}
			item.GetRootItem().SetAnchorOffsetY(dragData.TargetOffsetY);
			dragData.IsTweenMoving = false;
		}
	}

	[AsyncStateMachine(typeof(DragSortScrollView<, >._003CRefreshByDataAsync_003Ed__29))]
	public UniTask RefreshByDataAsync(IReadOnlyList<TData> data, bool playGridAnim = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnItemDragBegin(DragSortGridAbstract<TData> item)
	{
		if (item.DragData != null && !item.DragData.IsTweenMoving)
		{
			DragItem = item;
			DragItemBeginIndex = item.DragData.Index;
			item.GetRootItem().SetHierarchyIndex(CopyItemList.Count);
		}
	}

	public bool IsDragging()
	{
		return DragItem != null;
	}

	public void CancelDrag()
	{
		if (DragItem == null)
		{
			return;
		}
		bool flag = true;
		int index = DragItem.DragData.Index;
		if (index > DragItemBeginIndex)
		{
			flag = true;
			foreach (DragSortGridData dragData2 in DragDataList)
			{
				if (dragData2.Index >= DragItemBeginIndex && dragData2.Index < index)
				{
					dragData2.Index++;
				}
				dragData2.TargetOffsetY = CalcGridOffsetY(dragData2.Index);
				dragData2.IsTweenMoving = true;
			}
		}
		else
		{
			if (index >= DragItemBeginIndex)
			{
				if (DragItem.DragData != null)
				{
					DragItem.DragData.Index = DragItemBeginIndex;
				}
				OnItemDragEnd(DragItem);
				return;
			}
			flag = false;
			foreach (DragSortGridData dragData3 in DragDataList)
			{
				if (dragData3.Index <= DragItemBeginIndex && dragData3.Index > index)
				{
					dragData3.Index--;
				}
				dragData3.TargetOffsetY = CalcGridOffsetY(dragData3.Index);
				dragData3.IsTweenMoving = true;
			}
		}
		if (DragItem.DragData != null)
		{
			DragItem.DragData.Index = DragItemBeginIndex;
		}
		OnItemDragEnd(DragItem);
		UpdateItem();
		foreach (TProxy copyItem in CopyItemList)
		{
			if (copyItem.DragData != null)
			{
				DragSortGridData dragData = copyItem.DragData;
				if (((dragData.Index <= index) & flag) && dragData.Index > DragItemBeginIndex)
				{
					copyItem.GetRootItem().SetAnchorOffsetY(CalcGridOffsetY(dragData.Index - 1));
					dragData.IsTweenMoving = true;
				}
				else if (dragData.Index >= index && !flag && dragData.Index < DragItemBeginIndex)
				{
					copyItem.GetRootItem().SetAnchorOffsetY(CalcGridOffsetY(dragData.Index + 1));
					dragData.IsTweenMoving = true;
				}
			}
		}
	}

	private void UpdateItem()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		List<TProxy> list = new List<TProxy>();
		if (!ContentItem.HasValue || !ContentItem.Value.IsValid(false, false))
		{
			return;
		}
		float num = Math.Max(0f, ContentItem.Value.Get().GetAnchorOffsetY() / (ItemHeight + Spacing) - 1f);
		float num2 = Math.Min((ContentItem.Value.Get().GetAnchorOffsetY() + ScrollHeight) / (ItemHeight + Spacing) + 1f, DataList.Count - 1);
		foreach (TProxy copyItem in CopyItemList)
		{
			if (copyItem.DragData != null && ((float)copyItem.DragData.Index < num || (float)copyItem.DragData.Index > num2) && copyItem != DragItem)
			{
				list.Add(copyItem);
			}
		}
		foreach (TProxy item in list)
		{
			RecycleToPool(item);
		}
		foreach (DragSortGridData dragData in DragDataList)
		{
			if (!CopyItemMap.ContainsKey(dragData) && (float)dragData.Index >= num && (float)dragData.Index <= num2)
			{
				GetFromPool(dragData);
			}
		}
	}

	private void OnDragItemPositionChanged()
	{
		if (DragItem == null || DragItem.DragData == null)
		{
			return;
		}
		UUIItem rootItem = DragItem.GetRootItem();
		int num = DragItem.DragData.Index - 1;
		if (num >= 0)
		{
			DragSortGridAbstract<TData> dragSortGridAbstract = null;
			foreach (TProxy copyItem in CopyItemList)
			{
				if (copyItem.DragData != null && copyItem.DragData.Index == num)
				{
					dragSortGridAbstract = copyItem;
					break;
				}
			}
			if (dragSortGridAbstract != null && dragSortGridAbstract.DragData != null && rootItem.GetAnchorOffsetY() > dragSortGridAbstract.DragData.TargetOffsetY - 0.5f * ItemHeight)
			{
				DragItem.DragData.Index--;
				DragItem.DragData.TargetOffsetY = CalcGridOffsetY(DragItem.DragData.Index);
				SetGridIndex(dragSortGridAbstract, num + 1);
				return;
			}
		}
		int num2 = DragItem.DragData.Index + 1;
		if (num2 >= DataList.Count)
		{
			return;
		}
		DragSortGridAbstract<TData> dragSortGridAbstract2 = null;
		foreach (TProxy copyItem2 in CopyItemList)
		{
			if (copyItem2.DragData != null && copyItem2.DragData.Index == num2)
			{
				dragSortGridAbstract2 = copyItem2;
				break;
			}
		}
		if (dragSortGridAbstract2 != null && dragSortGridAbstract2.DragData != null && rootItem.GetAnchorOffsetY() < dragSortGridAbstract2.DragData.TargetOffsetY + 0.5f * ItemHeight)
		{
			DragItem.DragData.Index++;
			DragItem.DragData.TargetOffsetY = CalcGridOffsetY(DragItem.DragData.Index);
			SetGridIndex(dragSortGridAbstract2, num2 - 1);
		}
	}

	private void OnItemDrag(DragSortGridAbstract<TData> item)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		if (item != DragItem)
		{
			return;
		}
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		if (pointerEventDataPosition.HasValue && (double)pointerEventDataPosition.Value.Y < AutoScrollThreshold)
		{
			UUIScrollViewWithScrollbarComponent? targetScroll = TargetScroll;
			UUIScrollbarComponent val = ((targetScroll != null) ? targetScroll.VerticalScrollbarComp.Get() : null);
			if (val != null)
			{
				val.SetValue((float)((double)val.Value - MathUtils.Instance.RangeClamp((double)pointerEventDataPosition.Value.Y, AutoScrollThreshold, 0.0, MinScrollSpeed, MaxScrollSpeed)), true);
			}
		}
		double y = UiLayer.Instance.GetViewportSize().Y;
		if (pointerEventDataPosition.HasValue && (double)pointerEventDataPosition.Value.Y > y - AutoScrollThreshold)
		{
			UUIScrollViewWithScrollbarComponent? targetScroll2 = TargetScroll;
			UUIScrollbarComponent val2 = ((targetScroll2 != null) ? targetScroll2.VerticalScrollbarComp.Get() : null);
			if (val2 != null)
			{
				val2.SetValue((float)((double)val2.Value + MathUtils.Instance.RangeClamp(y - (double)pointerEventDataPosition.Value.Y, AutoScrollThreshold, 0.0, MinScrollSpeed, MaxScrollSpeed)), true);
			}
		}
		item.RefreshDragPosition();
		OnDragItemPositionChanged();
	}

	private void OnItemDragEnd(DragSortGridAbstract<TData> item)
	{
		if (DragItem != null)
		{
			if (DragItem.DragData != null)
			{
				SetGridIndex(DragItem, DragItem.DragData.Index);
			}
			DragItem = null;
		}
	}

	private void OnItemPointerDown(DragSortGridAbstract<TData> item)
	{
		if (item.DragData != null && !item.DragData.IsTweenMoving)
		{
			UiNavigationNewController.Instance.NotifyNavigationMousePositionDragState(state: true);
		}
		OnItemPointerDownCallback?.Invoke(item);
	}

	private void OnItemPointerUp(DragSortGridAbstract<TData> item)
	{
		OnItemPointerUpCallback?.Invoke(item);
		UiNavigationNewController.Instance.NotifyNavigationMousePositionDragState(state: false);
	}

	private void RecycleToPool(TProxy item)
	{
		int num = CopyItemList.IndexOf(item);
		if (num != -1)
		{
			CopyItemList.RemoveAt(num);
		}
		if (item.DragData != null)
		{
			CopyItemMap.Remove(item.DragData);
		}
		if (item.DragData != null)
		{
			item.DragData.IsTweenMoving = false;
			item.DragData = null;
		}
		if (item != null)
		{
			item.SetUiActive(visibility: false);
			PoolItemList.Add(item);
		}
	}

	private void RecycleAll()
	{
		foreach (TProxy item in new List<TProxy>(CopyItemList))
		{
			RecycleToPool(item);
		}
	}

	private TProxy CreateCopyItem(DragSortGridData dragData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (TemplateGrid == null || !ContentItem.HasValue || !((UnrealObject)ContentItem.Value.Get()).IsValid())
		{
			throw new Exception("TemplateGrid or ContentItem is null");
		}
		UUIItem val = LguiUtil.Instance.CopyItem(TemplateGrid, (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(ContentItem.Value));
		if (GridProxyCreateFunction == null)
		{
			throw new Exception("GridProxyCreateFunction is null");
		}
		TProxy val2 = GridProxyCreateFunction();
		val2.OnDragBeginCallback = OnItemDragBegin;
		val2.OnDragCallback = OnItemDrag;
		val2.OnDragEndCallback = OnItemDragEnd;
		val2.OnPointerDownCallback = OnItemPointerDown;
		val2.OnPointerUpCallback = OnItemPointerUp;
		if (((UActorComponent)val).GetOwner() != null)
		{
			val2.CreateThenShowByActor(((UActorComponent)val).GetOwner());
		}
		return val2;
	}

	private TProxy GetFromPool(DragSortGridData dragData)
	{
		TProxy val = null;
		if (PoolItemList.Count > 0)
		{
			int index = PoolItemList.Count - 1;
			val = PoolItemList[index];
			PoolItemList.RemoveAt(index);
		}
		if (val == null)
		{
			val = CreateCopyItem(dragData);
		}
		val.SetUiActive(visibility: true);
		val.DragData = dragData;
		SetGridIndex(val, val.DragData.Index, isTween: false);
		val.Refresh(DataList[dragData.OriginDataIndex], isSelected: false, dragData.Index);
		CopyItemList.Add(val);
		CopyItemMap[dragData] = val;
		return val;
	}

	public void Tick(float delta)
	{
		List<TProxy> copyItemList = CopyItemList;
		if (copyItemList == null)
		{
			return;
		}
		foreach (TProxy item in copyItemList)
		{
			UUIItem rootItem = item.GetRootItem();
			if (item.DragData == null)
			{
				continue;
			}
			DragSortGridData dragData = item.DragData;
			if (dragData.IsTweenMoving)
			{
				float anchorOffsetY = rootItem.GetAnchorOffsetY();
				if (Math.Abs(dragData.TargetOffsetY - anchorOffsetY) > 0.1f)
				{
					rootItem.SetAnchorOffsetY(MathUtils.Instance.Lerp(anchorOffsetY, dragData.TargetOffsetY, delta * 0.001f * SwapSpeed));
					continue;
				}
				rootItem.SetAnchorOffsetY(dragData.TargetOffsetY);
				dragData.IsTweenMoving = false;
			}
		}
	}

	public List<TData> GetSortedData()
	{
		List<DragSortGridData> list = new List<DragSortGridData>(DragDataList);
		list.Sort((DragSortGridData a, DragSortGridData b) => a.Index.CompareTo(b.Index));
		List<TData> list2 = new List<TData>();
		foreach (DragSortGridData item in list)
		{
			list2.Add(DataList[item.OriginDataIndex]);
		}
		return list2;
	}

	public bool HasChanged()
	{
		foreach (DragSortGridData dragData in DragDataList)
		{
			if (dragData.Index != dragData.OriginDataIndex)
			{
				return true;
			}
		}
		return false;
	}
}
