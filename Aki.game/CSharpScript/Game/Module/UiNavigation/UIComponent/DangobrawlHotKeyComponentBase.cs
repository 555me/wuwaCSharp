using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public abstract class DangobrawlHotKeyComponentBase : HotKeyComponent
{
	private UiNavigationViewHandle? CachedViewHandle;

	protected static DangoBrawlTouchController? Touch => DangoBrawlModel.Instance?.GetTouchController();

	protected static InteractionStateMachine? Fsm => Touch?.GetInteractionFsm();

	protected static DangoBrawlOperationDispatcher? Dispatcher => DangoBrawlModel.Instance?.GetOperationDispatcher();

	protected static DangoBrawlItemViewRegistry? Registry => DangoBrawlModel.Instance?.GetViewRegistry();

	protected static EInputPlatform? InputPlatform => Touch?.GetInputPlatform();

	protected static bool IsHolding => Fsm?.IsHolding() ?? false;

	protected static bool IsSticky => Fsm?.IsSticky() ?? false;

	protected static bool IsDragging => Touch?.DraggingUid.HasValue ?? false;

	protected static int? DraggingUid => Touch?.DraggingUid;

	protected static int? FsmSourceUid => Touch?.FsmSourceUid;

	protected static int CurrentOperatingUid => DraggingUid ?? FsmSourceUid ?? (-1);

	protected static DangoBrawlSelection? CurrentSelection => Touch?.GetContext().GetSelection();

	protected static DangoBrawlSelection? CurrentHovered => Touch?.GetContext().GetHoveredItem();

	protected DangobrawlHotKeyComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected abstract bool ShouldShow();

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		CachedViewHandle = viewHandle;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, ShouldShow());
	}

	protected void RequestRefresh()
	{
		CachedViewHandle?.MarkRefreshHotKeyDirty();
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(OnItemHoveredChange));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragBegin));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragEnd, (Action)OnDragEnd);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(OnItemHoveredChange));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragBegin));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragEnd, (Action)OnDragEnd);
		base.OnRemoveEventListener();
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		RequestRefresh();
	}

	private void OnItemHoveredChange(int uid, EDragSourceKind source)
	{
		RequestRefresh();
	}

	private void OnSelectionChanged()
	{
		RequestRefresh();
	}

	private void OnDragBegin(EDragSourceKind source, int configId)
	{
		RequestRefresh();
	}

	private void OnDragEnd()
	{
		RequestRefresh();
	}
}
