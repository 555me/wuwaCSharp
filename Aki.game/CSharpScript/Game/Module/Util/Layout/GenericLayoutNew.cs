using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util.Layout;

public class GenericLayoutNew<TGenericLayoutNewItem> : IGridPreserver
{
	private GridAppearAnimationBase? GridsController;

	private readonly UUILayoutBase? ProxyLayout;

	private UUIScrollViewWithScrollbarComponent? ScrollView;

	private readonly List<UUIItem> CopyItemList = new List<UUIItem>();

	private readonly List<UUIItem> PoolItemList = new List<UUIItem>();

	private UUIItem? OriginalItem;

	private readonly Dictionary<object, TGenericLayoutNewItem> ItemMap = new Dictionary<object, TGenericLayoutNewItem>();

	private List<TGenericLayoutNewItem> ItemList = new List<TGenericLayoutNewItem>();

	private readonly TLayoutRefresh<TGenericLayoutNewItem>? RefreshFunction;

	private int DisplayGridNum;

	private bool IsClear;

	private string? DisplayName;

	private bool NeedAnim = true;

	private bool IsUseByLayout = true;

	public UUIItem? TempOriginalItem => OriginalItem;

	public GenericLayoutNew(UUILayoutBase layout, TLayoutRefresh<TGenericLayoutNewItem>? refreshFunction, UUIItem? originalItem = null)
	{
		ProxyLayout = layout;
		RefreshFunction = refreshFunction;
		SaveOriginalItem(originalItem);
		GridsController = new InTurnGridAppearAnimation(this);
		GridsController.RegisterAnimController();
	}

	private void ClearItemList()
	{
		foreach (TGenericLayoutNewItem value in ItemMap.Values)
		{
			if (value is UiComponentAction uiComponentAction)
			{
				uiComponentAction.Destroy();
			}
		}
		ItemMap.Clear();
		ItemList.Clear();
	}

	private void SaveOriginalItem(UUIItem? originalItem)
	{
		if (OriginalItem == null)
		{
			UUIItem val = null;
			val = ((originalItem != null) ? originalItem : GetItemByIndex(0));
			if (val != null)
			{
				val.SetUIActive(false);
			}
			if (val != null)
			{
				val.SetUIParent(GetRootParentUiItem(), false);
			}
			OriginalItem = val;
			DisplayName = ((val != null) ? val.displayName : null);
		}
	}

	public void SetScrollView(UUIScrollViewWithScrollbarComponent scrollView)
	{
		ScrollView = scrollView;
		IsUseByLayout = false;
		GridsController?.RegisterAnimController();
	}

	public void PreLoadCopyItem(int preLoadNum)
	{
		for (int i = 0; i < preLoadNum; i++)
		{
			CreateCopyItem().SetUIActive(false);
		}
	}

	public UUIItem? GetRootUiItem()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)ProxyLayout).RootUIComp);
	}

	private UUIItem? GetRootParentUiItem()
	{
		return GetRootUiItem().GetParentAsUIItem();
	}

	private void RecycleToPool()
	{
		if (CopyItemList.Count > 0)
		{
			List<UUIItem> copyItemList = CopyItemList;
			UUIItem val = copyItemList[copyItemList.Count - 1];
			CopyItemList.RemoveAt(CopyItemList.Count - 1);
			val.SetUIActive(false);
			PoolItemList.Add(val);
		}
	}

	private UUIItem CreateCopyItem()
	{
		UUIItem val = LguiUtil.Instance.CopyItem(OriginalItem, (USceneComponent?)(object)GetRootUiItem());
		CopyItemList.Add(val);
		return val;
	}

	private void AddFromPool()
	{
		if (PoolItemList.Count > 0)
		{
			List<UUIItem> poolItemList = PoolItemList;
			UUIItem val = poolItemList[poolItemList.Count - 1];
			PoolItemList.RemoveAt(PoolItemList.Count - 1);
			val.SetUIActive(true);
			CopyItemList.Add(val);
		}
		else
		{
			CreateCopyItem().SetUIActive(true);
		}
	}

	private void ResetOriginalActor()
	{
		if (OriginalItem != null)
		{
			OriginalItem.SetUIActive(true);
			OriginalItem.SetUIParent(GetRootUiItem(), false);
			OriginalItem = null;
		}
	}

	private void Clear()
	{
		for (int i = 0; i < PoolItemList.Count; i++)
		{
			AActor owner = ((UActorComponent)PoolItemList[i]).GetOwner();
			if (owner != null && ((UnrealObject)owner).IsValid())
			{
				ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)PoolItemList[i]).GetOwner(), true);
			}
		}
		PoolItemList.Clear();
		for (int j = 0; j < CopyItemList.Count; j++)
		{
			AActor owner2 = ((UActorComponent)CopyItemList[j]).GetOwner();
			if (owner2 != null && ((UnrealObject)owner2).IsValid())
			{
				ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)CopyItemList[j]).GetOwner(), true);
			}
		}
		CopyItemList.Clear();
		ClearGridController();
	}

	public void ClearGridController()
	{
		if (GridsController != null)
		{
			GridsController.Clear();
			GridsController = null;
		}
	}

	public void SetNeedAnim(bool value)
	{
		NeedAnim = value;
	}

	public void RebuildLayoutByDataNew<T>(IReadOnlyList<T>? data, int? length = null)
	{
		SaveOriginalItem(null);
		ClearItemList();
		int num = data?.Count ?? 0;
		int num2 = length ?? num;
		int count = CopyItemList.Count;
		DisplayGridNum = num2;
		IsClear = false;
		if (num2 < CopyItemList.Count)
		{
			for (int i = 0; i < num2; i++)
			{
				CopyItemList[i].SetUIActive(true);
			}
			for (int j = num2; j < count; j++)
			{
				RecycleToPool();
			}
		}
		else if (num2 > CopyItemList.Count)
		{
			for (int k = 0; k < count; k++)
			{
				CopyItemList[k].SetUIActive(true);
			}
			for (int l = 0; l < num2 - count; l++)
			{
				AddFromPool();
			}
		}
		int num3 = 0;
		for (int m = 0; m < num2; m++)
		{
			UUIItem val = CopyItemList[m];
			val.displayName = DisplayName + "_" + m;
			object data2 = ((m < num) ? ((object)data[m]) : null);
			ILayoutItem<TGenericLayoutNewItem> layoutItem = RefreshFunction?.Invoke(data2, val, num3);
			if (layoutItem != null && layoutItem.Value != null)
			{
				ItemMap.Add(layoutItem.Key, layoutItem.Value);
				ItemList.Add(layoutItem.Value);
				num3++;
			}
		}
		if (GridsController != null && NeedAnim)
		{
			GridsController.PlayGridAnim(DisplayGridNum);
		}
	}

	public UUIItem? GetItemByIndex(int index)
	{
		if (ProxyLayout != null)
		{
			TArray<UUIItem> attachUIChildren = GetRootUiItem().GetAttachUIChildren();
			if (index < attachUIChildren.Num())
			{
				return attachUIChildren[index];
			}
		}
		return null;
	}

	public TGenericLayoutNewItem? GetLayoutItemByKey(object key)
	{
		if (ItemMap.TryGetValue(key, out var value))
		{
			return value;
		}
		return default;
	}

	public Dictionary<object, TGenericLayoutNewItem> GetLayoutItemMap()
	{
		return ItemMap;
	}

	public List<TGenericLayoutNewItem> GetLayoutItemList()
	{
		return ItemList;
	}

	public TGenericLayoutNewItem? GetLayoutItemByIndex(int index)
	{
		if (index >= 0 && index < ItemList.Count)
		{
			return ItemList[index];
		}
		return default;
	}

	public void ClearChildren()
	{
		if (!IsClear)
		{
			IsClear = true;
			((FScriptDelegate)((ULGUIBehaviour)ProxyLayout).OnLateUpdate).Unbind();
			ClearItemList();
			Clear();
			ResetOriginalActor();
		}
	}

	public void SetActive(bool bActive)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)ProxyLayout).RootUIComp.Get().SetUIActive(bActive);
	}

	public int GetDisplayGridNum()
	{
		return DisplayGridNum;
	}

	public int GetPreservedGridNum()
	{
		return CopyItemList.Count;
	}

	public int GetDisplayGridStartIndex()
	{
		return 0;
	}

	public int GetDisplayGridEndIndex()
	{
		return DisplayGridNum - 1;
	}

	public float GetGridAnimationInterval()
	{
		return ProxyLayout.GetGridAnimationInterval();
	}

	public float GetGridAnimationStartTime()
	{
		return ProxyLayout.GetGridAnimationStartTime();
	}

	public UUIItem? GetGrid(int gridIndex)
	{
		return GetItemByIndex(gridIndex % DisplayGridNum);
	}

	public UUIItem? GetGridByDisplayIndex(int displayIndex)
	{
		return GetItemByIndex(displayIndex);
	}

	public void BindLateUpdate(Action<float> callBack)
	{
		((ULGUIBehaviour)ProxyLayout).OnLateUpdate.Bind(callBack);
	}

	public void UnBindLateUpdate()
	{
		((FScriptDelegate)((ULGUIBehaviour)ProxyLayout).OnLateUpdate).Unbind();
	}

	public void NotifyAnimationStart()
	{
		ProxyLayout.SetInAnimation(true);
	}

	public void NotifyAnimationEnd()
	{
		ProxyLayout.SetInAnimation(false);
	}

	public UUIInturnAnimController? GetUiAnimController()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (IsUseByLayout)
		{
			UUILayoutBase? proxyLayout = ProxyLayout;
			UActorComponent obj = ((proxyLayout != null) ? ((UActorComponent)proxyLayout).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
			return (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		AUIBaseActor obj2 = ((scrollView != null) ? ((UUIScrollViewComponent)scrollView).GetContent() : null);
		UActorComponent obj3 = ((obj2 != null) ? ((AActor)obj2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		return (UUIInturnAnimController?)(object)((obj3 is UUIInturnAnimController) ? obj3 : null);
	}
}
