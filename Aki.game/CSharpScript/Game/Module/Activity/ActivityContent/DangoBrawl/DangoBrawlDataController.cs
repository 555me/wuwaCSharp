using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlDataController
{
	private readonly ActivityDangoBrawlData? ActivityData;

	private bool ViewIsInThreeChoose;

	private bool ViewLayerMode;

	private int LastEventSelectIndex = -1;

	private int ViewCost;

	public DangoBrawlDataController(ActivityDangoBrawlData data)
	{
		ActivityData = data;
	}

	public void Start()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnBagOperated));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragBegin));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragEnd, (Action)OnDragEnd);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagUpdated, (Action)OnDangoBrawlBagUpdated);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnDangoBrawlShopBought));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(OnShopSold));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnShopBench));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		UpdateViewCost();
	}

	public void Stop()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnBagOperated));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragBegin));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragEnd, (Action)OnDragEnd);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagUpdated, (Action)OnDangoBrawlBagUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnDangoBrawlShopBought));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(OnShopSold));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnShopBench));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
	}

	public void SetViewIsInThreeChoose(bool value)
	{
		ViewIsInThreeChoose = value;
	}

	public bool GetViewIsInThreeChoose()
	{
		return ViewIsInThreeChoose;
	}

	public void SetViewLayerMode(bool value)
	{
		ViewLayerMode = value;
	}

	public bool GetViewLayerMode()
	{
		return ViewLayerMode;
	}

	public void SetLastEventSelectIndex(int index)
	{
		LastEventSelectIndex = index;
	}

	public int GetLastEventSelectIndex()
	{
		return LastEventSelectIndex;
	}

	public int GetViewCost()
	{
		return ViewCost;
	}

	public void UpdateViewCost()
	{
		ViewCost = ActivityData?.GetBagWeight() ?? 0;
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlCostChanged);
	}

	public int GetDisplayCost()
	{
		return ViewCost + GetPreviewCost();
	}

	private int GetPreviewCost()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlTouchController dangoBrawlTouchController = DangoBrawlModel.Instance?.GetTouchController();
		if (dangoBrawlTouchController == null)
		{
			return 0;
		}
		IDragVisual dragVisual = dangoBrawlTouchController.DraggingVisual ?? dangoBrawlTouchController.GetInteractionFsm()?.GetPayLoad()?.Visual;
		if (dragVisual == null || (dragVisual.Source != EDragSourceKind.Shop && dragVisual.Source != EDragSourceKind.Bench))
		{
			return 0;
		}
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(dragVisual.ConfigId);
		if (!dangoBrawlItemById.HasValue)
		{
			return 0;
		}
		DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
		return valueOrDefault.Cost;
	}

	private void OnBagOperated(EBagOpKind kind, int uid)
	{
		if (kind == EBagOpKind.BagToBench || kind == EBagOpKind.BenchToBag)
		{
			UpdateViewCost();
		}
	}

	private void OnDragBegin(EDragSourceKind source, int configId)
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlCostChanged);
	}

	private void OnDragEnd()
	{
		UpdateViewCost();
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlCostChanged);
	}

	private void OnDangoBrawlBagUpdated()
	{
		UpdateViewCost();
	}

	private void OnDangoBrawlShopBought(int slotIndex, int uid, int configId, bool toBench)
	{
		UpdateViewCost();
	}

	private void OnShopSold(int itemUid)
	{
		UpdateViewCost();
	}

	private void OnShopBench(int mainUid, int uid, int configId, bool toBench, int[] sourceUids, EDragSourceKind[] sourceKinds)
	{
		UpdateViewCost();
	}
}
