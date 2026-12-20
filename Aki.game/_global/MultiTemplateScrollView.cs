using System;
using System.Collections.Generic;
using UnrealEngine;

public class MultiTemplateScrollView
{
	protected List<IMultiTemplateGridData> DataList = new List<IMultiTemplateGridData>();

	private readonly Dictionary<UUIItem, ISyncGridProxy> ProxyItems = new Dictionary<UUIItem, ISyncGridProxy>();

	private readonly UUIInturnAnimController? InturnAnimController;

	public readonly UUIMultiTemplateScrollViewComponent ScrollView;

	public MultiTemplateScrollView(UUIMultiTemplateScrollViewComponent scrollView)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ScrollView = scrollView;
		ScrollView.OnItemCreate.Bind((Action<int, AUIBaseActor>)OnItemCreate);
		ScrollView.OnItemRefresh.Bind((Action<int, AUIBaseActor>)OnItemRefresh);
		ScrollView.OnItemClear.Bind((Action<int, AUIBaseActor>)OnItemClear);
		ScrollView.OnCheckItemNavigable.Bind((Func<int, bool>)OnCheckItemNavigable);
		TWeakObjectPtr<AUIBaseActor> content = ((UUIScrollViewComponent)ScrollView).Content;
		if (content.IsValid(false, false))
		{
			TArray<UActorComponent> val = ((AActor)content.Get()).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
			if (val != null && val.Num() > 0)
			{
				UActorComponent val2 = val.Get(0);
				InturnAnimController = (UUIInturnAnimController?)(object)((val2 is UUIInturnAnimController) ? val2 : null);
			}
		}
	}

	public void RefreshByData(MultiTemplateScrollViewRefreshContext context)
	{
		List<IMultiTemplateGridData> list = (DataList = new List<IMultiTemplateGridData>(context.DataList));
		TArray<int> val = new TArray<int>();
		foreach (IMultiTemplateGridData item in list)
		{
			val.Add(item.GetTemplateIndex());
		}
		ScrollView.RefreshByData(val, context.KeepContentPosition, context.ScrollToGridIndex);
		if (context.PlayGridAnim)
		{
			PlayGridAnim(context.GridAnimName);
		}
	}

	private void OnItemCreate(int gridIndex, AUIBaseActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemCreate] 无效的Actor", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		if (gridIndex < 0 || gridIndex >= DataList.Count)
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemCreate] 无效的gridIndex", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		UUIItem uIItem = actor.GetUIItem();
		if (uIItem == null || !((UnrealObject)uIItem).IsValid())
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemCreate] 无效的item", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		if (ProxyItems.ContainsKey(uIItem))
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemCreate] 重复触发Proxy的创建", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		ISyncGridProxy syncGridProxy = DataList[gridIndex].CreateProxy();
		syncGridProxy.GridIndex = gridIndex;
		syncGridProxy.CreateThenShowByActor((AActor)(object)actor);
		ProxyItems[uIItem] = syncGridProxy;
	}

	private void OnItemRefresh(int gridIndex, AUIBaseActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemRefresh] 无效的Actor", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		UUIItem uIItem = actor.GetUIItem();
		if (uIItem == null || !((UnrealObject)uIItem).IsValid())
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemRefresh] 无效的item", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		if (!ProxyItems.TryGetValue(uIItem, out ISyncGridProxy value))
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemRefresh] proxy未创建", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		IMultiTemplateGridData multiTemplateGridData = DataList[gridIndex];
		value.GridIndex = gridIndex;
		value.Refresh(multiTemplateGridData.Data);
	}

	private void OnItemClear(int gridIndex, AUIBaseActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemClear] 无效的Actor", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		UUIItem uIItem = actor.GetUIItem();
		if (uIItem == null || !((UnrealObject)uIItem).IsValid())
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemClear] 无效的item", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		if (!ProxyItems.TryGetValue(uIItem, out ISyncGridProxy value))
		{
			Log.Instance.Error((ELogModule)301, (ELogAuthor)44, "[MultiTemplateScrollView] [OnItemClear] proxy未创建", new ReadOnlySpan<(string, object)>(("gridIndex", (object)gridIndex)));
			return;
		}
		value.GridIndex = gridIndex;
		value.Clear();
	}

	public bool IsGridDisplaying(int gridIndex)
	{
		return ScrollView.IsInDisplayRange(gridIndex, true);
	}

	private bool OnCheckItemNavigable(int gridIndex)
	{
		if (gridIndex < 0 || gridIndex >= DataList.Count)
		{
			return true;
		}
		return DataList[gridIndex].IsNavigable();
	}

	public ISyncGridProxy? GetProxyByGridIndex(int gridIndex)
	{
		UUIItem gridItem = ScrollView.GetGridItem(gridIndex);
		if (gridItem == null || !((UnrealObject)gridItem).IsValid())
		{
			return null;
		}
		if (ProxyItems.TryGetValue(gridItem, out ISyncGridProxy value))
		{
			return value;
		}
		return null;
	}

	public bool RefreshProxyDirectly(int gridIndex)
	{
		ISyncGridProxy proxyByGridIndex = GetProxyByGridIndex(gridIndex);
		if (proxyByGridIndex == null)
		{
			return false;
		}
		proxyByGridIndex.Refresh(DataList[gridIndex].Data);
		return true;
	}

	public bool RefreshProxyByData(int gridIndex, IMultiTemplateGridData data)
	{
		ISyncGridProxy proxyByGridIndex = GetProxyByGridIndex(gridIndex);
		if (proxyByGridIndex == null)
		{
			return false;
		}
		DataList[gridIndex] = data;
		proxyByGridIndex.Refresh(data.Data);
		return true;
	}

	public void PlayGridAnim(string animName)
	{
		if (InturnAnimController != null)
		{
			InturnAnimController.Play(animName, -1, true);
		}
	}
}
