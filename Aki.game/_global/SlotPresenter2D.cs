using System.Collections.Generic;

public class SlotPresenter2D : SlotPresenterBase<FormationRoleSlot>
{
	public List<FormationRoleSlot> RoleSlots => Items;

	protected override FormationRoleSlot CreateSlotView(int position, IFormationProvider provider)
	{
		return new FormationRoleSlot(position, provider);
	}

	protected override FormationRoleDragItem CreateDragRoleItem()
	{
		return new FormationRoleDragItem();
	}

	protected override void DestroyItem(FormationRoleSlot slot)
	{
		slot.Reset();
	}
}
