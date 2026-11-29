using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILookAtBubbleEntityConfigT
{
	public int BubbleEntity { get; set; }

	public List<int> RangeEntities { get; set; }

	public IEntityLookAtPerformT EntityLookAtPerform { get; set; }

	public ILookAtBubbleEntityConfigT()
	{
		BubbleEntity = 0;
		RangeEntities = null;
		EntityLookAtPerform = null;
	}
}
