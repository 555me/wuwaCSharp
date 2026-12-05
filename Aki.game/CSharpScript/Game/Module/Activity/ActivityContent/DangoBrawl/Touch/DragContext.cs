using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class DragContext
{
	public UUIItem? DragLayer;

	private DangoBrawlSelection? HoveredItem;

	private DangoBrawlSelection? Selection;

	public void Start()
	{
	}

	public void Stop()
	{
		DragLayer = null;
		Selection = null;
		HoveredItem = null;
	}

	public DangoBrawlSelection? GetHoveredItem()
	{
		return HoveredItem;
	}

	public bool IsHovered(EDragSourceKind source, int uid)
	{
		DangoBrawlSelection? hoveredItem = HoveredItem;
		if (hoveredItem != null && hoveredItem.Source == source)
		{
			DangoBrawlSelection? hoveredItem2 = HoveredItem;
			if (hoveredItem2 == null)
			{
				return false;
			}
			return hoveredItem2.Id == uid;
		}
		return false;
	}

	public void SetHoveredItem(EDragSourceKind source, int uid)
	{
		if (!IsHovered(source, uid))
		{
			HoveredItem = new DangoBrawlSelection
			{
				Source = source,
				Id = uid
			};
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemHoveredChange, uid, source);
		}
	}

	public void ClearHoveredItem()
	{
		if (HoveredItem != null)
		{
			EDragSourceKind source = HoveredItem.Source;
			HoveredItem = null;
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemHoveredChange, 0, source);
		}
	}

	public void ClearHoveredItemIfMatch(EDragSourceKind source, int uid)
	{
		if (IsHovered(source, uid))
		{
			HoveredItem = null;
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemHoveredChange, 0, source);
		}
	}

	public DangoBrawlSelection? GetSelection()
	{
		return Selection;
	}

	public bool IsSelected(EDragSourceKind source, int id)
	{
		DangoBrawlSelection? selection = Selection;
		if (selection != null && selection.Source == source)
		{
			DangoBrawlSelection? selection2 = Selection;
			if (selection2 == null)
			{
				return false;
			}
			return selection2.Id == id;
		}
		return false;
	}

	public void ToggleSelection(EDragSourceKind source, int id)
	{
		if (id >= 0)
		{
			if (IsSelected(source, id))
			{
				ClearSelection();
				return;
			}
			Selection = new DangoBrawlSelection
			{
				Source = source,
				Id = id
			};
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlSelectionChanged);
		}
	}

	public void SetSelection(EDragSourceKind source, int id)
	{
		if (id >= 0 && !IsSelected(source, id))
		{
			Selection = new DangoBrawlSelection
			{
				Source = source,
				Id = id
			};
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlSelectionChanged);
		}
	}

	public void ClearSelectionIfMatch(EDragSourceKind source, int id)
	{
		if (IsSelected(source, id))
		{
			Selection = null;
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlSelectionChanged);
		}
	}

	public void ClearSelection()
	{
		if (Selection != null)
		{
			Selection = null;
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlSelectionChanged);
		}
	}
}
