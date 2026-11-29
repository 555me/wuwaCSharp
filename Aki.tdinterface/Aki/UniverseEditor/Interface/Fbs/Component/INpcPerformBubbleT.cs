using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcPerformBubbleT
{
	public IBubbleIndexT Bubble { get; set; }

	public int Rate { get; set; }

	public INpcPerformBubbleT()
	{
		Bubble = null;
		Rate = 0;
	}
}
