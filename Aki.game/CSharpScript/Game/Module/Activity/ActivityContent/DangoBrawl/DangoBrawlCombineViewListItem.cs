using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineViewListItem : GridProxyAbstract<DangoBrawlCombineViewListItemData>
{
	private enum EItemComponents
	{
		PrefabItem,
		ItemLayout,
		PlusLayout,
		PlusItem,
		BtnCombine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineViewListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineViewListItem dangoBrawlCombineViewListItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIItem? item = dangoBrawlCombineViewListItem.GetItem(3);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem item2 = dangoBrawlCombineViewListItem.GetItem(0);
					UUIHorizontalLayout horizontalLayout = dangoBrawlCombineViewListItem.GetHorizontalLayout(1);
					UUIItem val = LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)((ULGUIBehaviour)horizontalLayout).RootUIComp.Get());
					val.SetUIActive(false);
					Func<DangoBrawlCombineViewGrid> gridProxyCreateFunction = dangoBrawlCombineViewListItem.CreateMaterialGrid;
					AActor owner = ((UActorComponent)val).GetOwner();
					dangoBrawlCombineViewListItem.ItemGridLayout = new GenericLayout<DangoBrawlCombineViewGrid, DangoBrawlCombineViewGridData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					dangoBrawlCombineViewListItem.BtnCombineItem = new DangoBrawlCombineViewBtnItem();
					dangoBrawlCombineViewListItem.BtnCombineItem.OnClickOperationCombine = dangoBrawlCombineViewListItem.OnClickCombine;
					dangoBrawlCombineViewListItem.ResultGrid = new DangoBrawlCombineViewGrid();
					dangoBrawlCombineViewListItem.BindGridCallbacks(dangoBrawlCombineViewListItem.ResultGrid);
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlCombineViewListItem.ResultGrid.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						dangoBrawlCombineViewListItem.BtnCombineItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlCombineViewListItem.GetItem(4)).GetOwner())
					});
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	public Action<DangoBrawlCombineRowData>? OnCombineClick;

	public Action<int, UUIItem?>? OnGridClick;

	public Func<int, bool>? IsGridSelected;

	private DangoBrawlCombineViewGrid? ResultGrid;

	private GenericLayout<DangoBrawlCombineViewGrid, DangoBrawlCombineViewGridData>? ItemGridLayout;

	private DangoBrawlCombineViewBtnItem? BtnCombineItem;

	private readonly List<UUIItem> PlusPool = new List<UUIItem>();

	private DangoBrawlCombineViewListItemData? CurrentData;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		InitSequencePlayer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearSequencePlayer();
	}

	private DangoBrawlCombineViewGrid CreateMaterialGrid()
	{
		DangoBrawlCombineViewGrid dangoBrawlCombineViewGrid = new DangoBrawlCombineViewGrid();
		BindGridCallbacks(dangoBrawlCombineViewGrid);
		return dangoBrawlCombineViewGrid;
	}

	private void InitSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void BindGridCallbacks(DangoBrawlCombineViewGrid grid)
	{
		grid.OnGridClick = (int itemId, UUIItem? navItem) =>
		{
			OnGridClick?.Invoke(itemId, navItem);
		};
		grid.IsSelected = (int itemId) => IsGridSelected?.Invoke(itemId) ?? false;
	}

	public override void Refresh(DangoBrawlCombineViewListItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		DangoBrawlCombineRowData rowData = data.RowData;
		List<DangoBrawlCombineViewGridData> list = BuildSourceGridDatas(rowData);
		NoLinq.SortStable<DangoBrawlCombineViewGridData>(list, (Comparison<DangoBrawlCombineViewGridData>)((DangoBrawlCombineViewGridData left, DangoBrawlCombineViewGridData right) =>
		{
			int num = GetSourceSortTier(left).CompareTo(GetSourceSortTier(right));
			return (num == 0) ? left.ItemId.CompareTo(right.ItemId) : num;
		}));
		List<DangoBrawlCombineViewGridData> list2 = list;
		ResultGrid.RefreshByGridData(BuildResultGridData(rowData.ResultItemId));
		ItemGridLayout.RefreshByData(list2);
		RefreshPlusItems(Math.Max(0, list2.Count - 1));
		RefreshCombineButton(data.AllowCombine && rowData.CanCombine, rowData.IsLock);
		SequencePlayer?.PlaySequencePurely("Start");
	}

	private void RefreshCombineButton(bool isShow, bool isLock)
	{
		if (BtnCombineItem != null)
		{
			BtnCombineItem.SetUiActive(isShow);
			if (isShow)
			{
				BtnCombineItem.SetLock(isLock);
			}
		}
	}

	public void RefreshGridSelection()
	{
		ResultGrid?.SetSelected(IsGridSelected?.Invoke(ResultGrid.ItemId) ?? false);
		if (ItemGridLayout == null)
		{
			return;
		}
		foreach (DangoBrawlCombineViewGrid layoutItem in ItemGridLayout.GetLayoutItemList())
		{
			layoutItem.SetSelected(IsGridSelected?.Invoke(layoutItem.ItemId) ?? false);
		}
	}

	private void RefreshPlusItems(int visibleCount)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Nullable val = ((horizontalLayout != null) ? new Nullable(((ULGUIBehaviour)horizontalLayout).RootUIComp) : ((Nullable)null));
		if (item != null && val.HasValue)
		{
			while (PlusPool.Count < visibleCount)
			{
				LguiUtil instance = LguiUtil.Instance;
				Nullable val2 = val;
				UUIItem val3 = instance.CopyItem(item, (USceneComponent?)(object)(val2.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val2.GetValueOrDefault()) : null));
				val3.SetUIActive(false);
				PlusPool.Add(val3);
			}
			for (int i = 0; i < PlusPool.Count; i++)
			{
				PlusPool[i].SetUIActive(i < visibleCount);
			}
		}
	}

	private List<DangoBrawlCombineViewGridData> BuildSourceGridDatas(DangoBrawlCombineRowData rowData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<DangoBrawlCombineViewGridData> list = new List<DangoBrawlCombineViewGridData>();
		Nullable dangoBrawlItemComposeById = DangoBrawlConfig.Instance.GetDangoBrawlItemComposeById(rowData.ComposeId);
		object obj;
		if (!dangoBrawlItemComposeById.HasValue)
		{
			obj = null;
		}
		else
		{
			DangoBrawlItemCompose valueOrDefault = dangoBrawlItemComposeById.GetValueOrDefault();
			obj = valueOrDefault.GetNeedItemsArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		int[] array = (int[])obj;
		if (array.Length == 0)
		{
			return list;
		}
		for (int i = 0; i < array.Length; i++)
		{
			int itemId = array[i];
			int itemUid = ((i < rowData.SourceItems.Length) ? rowData.SourceItems[i].Uid : 0);
			EDragSourceKind source = ((i >= rowData.SourceItems.Length) ? EDragSourceKind.Bag : rowData.SourceItems[i].Source);
			list.Add(BuildMaterialGridData(itemUid, itemId, source));
		}
		return list;
	}

	private DangoBrawlCombineViewGridData BuildMaterialGridData(int itemUid, int itemId, EDragSourceKind source)
	{
		bool flag = itemUid > 0;
		bool flag2 = flag;
		if (flag2)
		{
			bool flag3 = (uint)(source - 1) <= 1u;
			flag2 = flag3;
		}
		bool isExist = flag2;
		bool flag4 = flag && source == EDragSourceKind.Shop;
		return new DangoBrawlCombineViewGridData
		{
			ItemUid = itemUid,
			ItemId = itemId,
			IsExist = isExist,
			IsShop = (flag4 ? new bool?(true) : ((bool?)null))
		};
	}

	private DangoBrawlCombineViewGridData BuildResultGridData(int resultItemId)
	{
		return new DangoBrawlCombineViewGridData
		{
			ItemUid = 0,
			ItemId = resultItemId,
			IsExist = false,
			IsShop = null
		};
	}

	private static int GetSourceSortTier(DangoBrawlCombineViewGridData item)
	{
		if (item.IsExist)
		{
			return 0;
		}
		if (item.IsShop == true)
		{
			return 1;
		}
		return 2;
	}

	private void OnClickCombine()
	{
		DangoBrawlCombineViewListItemData currentData = CurrentData;
		if (currentData != null && currentData.AllowCombine && currentData.RowData.CanCombine)
		{
			if (currentData.RowData.IsLock)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips008");
			}
			else if (!DangoBrawlViewManager.TryBlockIfThreeChoose())
			{
				OnCombineClick?.Invoke(currentData.RowData);
			}
		}
	}
}
