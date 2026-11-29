using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemDeliver;

public class ArbitraryDeliver : Deliver
{
	public List<ArbitraryDiliverSlot> ItemSlotInfo;

	public ArbitraryDeliver()
	{
		Type = EDeliverType.ArbitraryDeliver;
		ItemSlotInfo = new List<ArbitraryDiliverSlot>();
	}
}
