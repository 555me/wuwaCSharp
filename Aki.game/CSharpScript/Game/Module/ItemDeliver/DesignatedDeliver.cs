using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemDeliver;

public class DesignatedDeliver : Deliver
{
	public List<DesignatedDeliverSlot> ItemSlotInfo;

	public DesignatedDeliver()
	{
		Type = EDeliverType.DesignatedDeliver;
		ItemSlotInfo = new List<DesignatedDeliverSlot>();
	}
}
