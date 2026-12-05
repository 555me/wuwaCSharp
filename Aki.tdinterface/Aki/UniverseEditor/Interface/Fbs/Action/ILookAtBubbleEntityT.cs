using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILookAtBubbleEntityT
{
	public EDefaultLookAtType Type { get; set; }

	public List<ILookAtBubbleEntityConfigT> BubbleEntityConfig { get; set; }

	public ILookAtBubbleEntityT()
	{
		Type = EDefaultLookAtType.LookAtBubbleEntity;
		BubbleEntityConfig = null;
	}
}
