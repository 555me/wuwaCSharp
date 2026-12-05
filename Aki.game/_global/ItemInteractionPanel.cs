using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemInteractionPanel : UiPanelBase
{
	private enum EChildType
	{
		TitleSprite,
		TitleText,
		ContentSprite,
		TitleHorizontalItem,
		MainTypeItem,
		LoopScrollView,
		SourceItemGridItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemInteractionPanel _003C_003E4__this;

		public IItemInteractionPanel itemInteractionPanelInfo;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemInteractionPanel itemInteractionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					itemInteractionPanel.ItemInteractionPanelInfo = itemInteractionPanelInfo;
					itemInteractionPanel.RefreshItemDataMap();
					UniTask val = itemInteractionPanel.RefreshMainTypeExtendToggle();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__15>(ref val2, ref this);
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
				if (itemInteractionPanel.MainTypeIdList.Count > 0)
				{
					int mainTypeId = itemInteractionPanel.MainTypeIdList[0];
					itemInteractionPanel.SelectedMainType(mainTypeId);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshMainTypeExtendToggle_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemInteractionPanel _003C_003E4__this;

		private UUIItem _003CsourceMainTypeItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemInteractionPanel itemInteractionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					itemInteractionPanel.ClearMainTypeItem();
					_003CsourceMainTypeItem_003E5__2 = itemInteractionPanel.GetItem(4);
					AActor owner = ((UActorComponent)_003CsourceMainTypeItem_003E5__2).GetOwner();
					_003CsourceMainTypeItem_003E5__2.SetUIActive(true);
					List<UniTask> list = new List<UniTask>();
					List<int>.Enumerator enumerator = itemInteractionPanel.MainTypeIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							AActor actor = LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)itemInteractionPanel.GetItem(3));
							ItemInteractionPanelMainTypeItem itemInteractionPanelMainTypeItem = new ItemInteractionPanelMainTypeItem();
							itemInteractionPanelMainTypeItem.BindOnExtendToggleStateChanged(itemInteractionPanel.OnMainTypeExtendToggleStateChanged);
							list.Add(itemInteractionPanelMainTypeItem.CreateByActorAsync(actor, current));
							itemInteractionPanel.MainTypeItemMap[current] = itemInteractionPanelMainTypeItem;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMainTypeExtendToggle_003Ed__25>(ref val2, ref this);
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
				_003CsourceMainTypeItem_003E5__2.SetUIActive(false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsourceMainTypeItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsourceMainTypeItem_003E5__2 = null;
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

	private IItemInteractionPanel? ItemInteractionPanelInfo;

	private readonly Dictionary<int, List<ItemInteractionPanelItemData>> ItemDataMainTypeMap = new Dictionary<int, List<ItemInteractionPanelItemData>>();

	private readonly Dictionary<int, ItemInteractionPanelItemData> ItemDataMap = new Dictionary<int, ItemInteractionPanelItemData>();

	private readonly List<int> MainTypeIdList = new List<int>();

	private List<ItemInteractionPanelItemData> CurrentItemDataList = new List<ItemInteractionPanelItemData>();

	private readonly Dictionary<int, ItemInteractionPanelMainTypeItem> MainTypeItemMap = new Dictionary<int, ItemInteractionPanelMainTypeItem>();

	private LoopScrollView<ItemInteractionMediumItemGrid, ItemInteractionPanelItemData>? ItemScrollView;

	private Action<ItemInteractionPanelItemData>? OnItemExtendToggleStateChangedCallback;

	private Action<ItemInteractionPanelItemData>? OnReduceButtonTriggerCallback;

	private Func<ItemInteractionPanelItemData, bool>? OnCanExecuteChangeCallback;

	private ItemInteractionPanelMainTypeItem? SelectedMainTypeItem;

	private ItemInteractionPanelItemData? CurrentSelectedData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUILoopScrollViewComponent)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(5);
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		ItemScrollView = new LoopScrollView<ItemInteractionMediumItemGrid, ItemInteractionPanelItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__15))]
	public UniTask Refresh(IItemInteractionPanel itemInteractionPanelInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemInteractionPanelInfo = itemInteractionPanelInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ItemInteractionMediumItemGrid OnGridProxyCreate()
	{
		ItemInteractionMediumItemGrid itemInteractionMediumItemGrid = new ItemInteractionMediumItemGrid();
		itemInteractionMediumItemGrid.BindOnExtendToggleStateChanged(OnItemExtendToggleStateChanged);
		itemInteractionMediumItemGrid.BindOnCanExecuteChange(OnCanExecuteChange);
		itemInteractionMediumItemGrid.BindReduceLongPress(OnReduceButtonLongPress);
		return itemInteractionMediumItemGrid;
	}

	private void OnReduceButtonLongPress(bool isShortPress, MediumItemGrid mediumItemGrid, object? data)
	{
		if (data != null)
		{
			ItemInteractionPanelItemData obj = data as ItemInteractionPanelItemData;
			if (OnReduceButtonTriggerCallback != null)
			{
				OnReduceButtonTriggerCallback(obj);
			}
		}
	}

	private void OnItemExtendToggleStateChanged(MediumItemGridExtendCallback callbackParameter)
	{
		ItemInteractionPanelItemData itemInteractionPanelItemData = callbackParameter.Data as ItemInteractionPanelItemData;
		SetItemGridSelected(bSelected: true, itemInteractionPanelItemData);
		if (OnItemExtendToggleStateChangedCallback != null)
		{
			OnItemExtendToggleStateChangedCallback(itemInteractionPanelItemData);
		}
	}

	private bool OnCanExecuteChange(object? data, bool isForceSelected, EToggleState state)
	{
		ItemInteractionPanelItemData itemInteractionPanelItemData = data as ItemInteractionPanelItemData;
		if (CurrentSelectedData != null && CurrentSelectedData.IsSelected && itemInteractionPanelItemData == CurrentSelectedData)
		{
			return false;
		}
		if (CurrentItemDataList.IndexOf(itemInteractionPanelItemData) < 0)
		{
			return false;
		}
		if (OnCanExecuteChangeCallback != null)
		{
			return OnCanExecuteChangeCallback(itemInteractionPanelItemData);
		}
		return true;
	}

	public void BindOnReduceButtonTrigger(Action<ItemInteractionPanelItemData> onReduceButtonTriggerCallback)
	{
		OnReduceButtonTriggerCallback = onReduceButtonTriggerCallback;
	}

	public void BindOnItemExtendToggleStateChanged(Action<ItemInteractionPanelItemData> onItemExtendToggleStateChangedCallback)
	{
		OnItemExtendToggleStateChangedCallback = onItemExtendToggleStateChangedCallback;
	}

	public void BindOnCanExecuteChange(Func<ItemInteractionPanelItemData, bool> onCanExecuteChangeCallback)
	{
		OnCanExecuteChangeCallback = onCanExecuteChangeCallback;
	}

	protected override void OnBeforeDestroy()
	{
		MainTypeIdList.Clear();
		CurrentItemDataList.Clear();
		ItemScrollView = null;
		SelectedMainTypeItem = null;
		ItemDataMainTypeMap.Clear();
		ItemDataMap.Clear();
		OnItemExtendToggleStateChangedCallback = null;
		OnReduceButtonTriggerCallback = null;
		ClearMainTypeItem();
	}

	private void RefreshItemDataMap()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ItemDataMainTypeMap.Clear();
		ItemDataMap.Clear();
		MainTypeIdList.Clear();
		CurrentItemDataList.Clear();
		InventoryConfig instance = InventoryConfig.Instance;
		foreach (IItemInteractionPanelItemInfo itemInfo in ItemInteractionPanelInfo.ItemInfoList)
		{
			int itemConfigId = itemInfo.ItemConfigId;
			Nullable itemConfig = instance.GetItemConfig(itemConfigId);
			if (itemConfig.HasValue)
			{
				ItemInfo value = itemConfig.Value;
				int mainTypeId = value.MainTypeId;
				value = itemConfig.Value;
				ItemInteractionPanelItemData itemInteractionPanelItemData = new ItemInteractionPanelItemData(itemInfo, value.QualityId);
				if (ItemDataMainTypeMap.TryGetValue(mainTypeId, out List<ItemInteractionPanelItemData> value2))
				{
					value2.Add(itemInteractionPanelItemData);
				}
				else
				{
					ItemDataMainTypeMap[mainTypeId] = new List<ItemInteractionPanelItemData> { itemInteractionPanelItemData };
					MainTypeIdList.Add(mainTypeId);
				}
				ItemDataMap[itemConfigId] = itemInteractionPanelItemData;
			}
		}
		foreach (List<ItemInteractionPanelItemData> value3 in ItemDataMainTypeMap.Values)
		{
			value3.Sort((ItemInteractionPanelItemData a, ItemInteractionPanelItemData b) =>
			{
				int qualityId = a.GetQualityId();
				int qualityId2 = b.GetQualityId();
				if (qualityId != qualityId2)
				{
					return qualityId - qualityId2;
				}
				int itemCount = a.GetItemCount();
				int itemCount2 = b.GetItemCount();
				return (itemCount != itemCount2) ? (itemCount2 - itemCount) : (a.ItemConfigId - b.ItemConfigId);
			});
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshMainTypeExtendToggle_003Ed__25))]
	private UniTask RefreshMainTypeExtendToggle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMainTypeExtendToggle_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMainTypeExtendToggle_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnMainTypeExtendToggleStateChanged(int mainTypeId)
	{
		SelectedMainType(mainTypeId);
	}

	public void SelectedMainType(int mainTypeId)
	{
		RefreshItemPanel(ItemDataMainTypeMap[mainTypeId]);
		SelectedMainTypeItem?.SetSelected(bSelected: false);
		if (MainTypeItemMap.TryGetValue(mainTypeId, out ItemInteractionPanelMainTypeItem value))
		{
			value.SetSelected(bSelected: true);
			value.SetRedDotVisible(bVisible: false);
			SelectedMainTypeItem = value;
		}
	}

	public void SetMainTypeRedDotVisible(int mainTypeId, bool bVisible)
	{
		if (MainTypeItemMap.TryGetValue(mainTypeId, out ItemInteractionPanelMainTypeItem value))
		{
			value.SetRedDotVisible(bVisible);
		}
	}

	private void ClearMainTypeItem()
	{
		foreach (ItemInteractionPanelMainTypeItem value in MainTypeItemMap.Values)
		{
			value.Destroy();
		}
		MainTypeItemMap.Clear();
	}

	public void RefreshItemPanel(List<ItemInteractionPanelItemData> itemDataList)
	{
		ItemScrollView?.RefreshByData(itemDataList);
		CurrentItemDataList = itemDataList;
		CurrentSelectedData = null;
	}

	public void RefreshItemGrid(ItemInteractionPanelItemData data)
	{
		int num = CurrentItemDataList.IndexOf(data);
		if (num >= 0)
		{
			ItemScrollView?.RefreshGridProxy(num);
		}
	}

	public void SetItemGridSelected(bool bSelected, ItemInteractionPanelItemData data)
	{
		int num = CurrentItemDataList.IndexOf(data);
		if (num >= 0)
		{
			data.IsSelected = bSelected;
			if (bSelected)
			{
				CurrentSelectedData = data;
			}
			else
			{
				CurrentSelectedData = null;
			}
			ItemScrollView?.RefreshGridProxy(num);
		}
	}

	public List<ItemInteractionPanelItemData> GetCurrentItemDataList()
	{
		return CurrentItemDataList;
	}

	public ItemInteractionPanelItemData? GetItemData(int itemConfigId)
	{
		if (ItemDataMap.TryGetValue(itemConfigId, out ItemInteractionPanelItemData value))
		{
			return value;
		}
		return null;
	}

	public IReadOnlyDictionary<int, List<ItemInteractionPanelItemData>> GetItemDataMainTypeMap()
	{
		return ItemDataMainTypeMap;
	}

	public IReadOnlyList<int> GetMainTypeIdList()
	{
		return MainTypeIdList;
	}
}
