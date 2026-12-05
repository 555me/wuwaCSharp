using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class FormationDragData
{
	public List<IDraggableSlot> DraggableSlots = new List<IDraggableSlot>();

	public FormationRoleDragItem? DragRoleItem;

	public Func<UniTask>? PrepareDragVisuals;

	public HashSet<int> CustomShieldHotKeyComponentSet = new HashSet<int>();

	public Action<int, int, int, int>? ExchangeRoleCallBack;

	public int DragItemPosition;

	public Vector2D CurDragPos = Vector2D.Create();

	public Vector2D LastDragPos = Vector2D.Create();

	public Vector2D TempAnchorOffset = Vector2D.Create();

	public Vector TempPointerPosition = Vector.Create();

	public List<IDraggableSlot> FormationRoleViewList
	{
		get
		{
			return DraggableSlots;
		}
		set
		{
			DraggableSlots = value;
		}
	}

	public void ClearData()
	{
		DragRoleItem = null;
		PrepareDragVisuals = null;
		foreach (IDraggableSlot draggableSlot in DraggableSlots)
		{
			draggableSlot.Reset();
		}
		DraggableSlots = new List<IDraggableSlot>();
		CustomShieldHotKeyComponentSet.Clear();
	}
}
