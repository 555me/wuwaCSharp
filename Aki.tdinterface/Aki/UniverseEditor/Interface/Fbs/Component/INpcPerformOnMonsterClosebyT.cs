using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcPerformOnMonsterClosebyT
{
	public float Range { get; set; }

	public IMontageIdT Montage { get; set; }

	public IBubbleIndexT Bubble { get; set; }

	public int BubbleRate { get; set; }

	public INpcPerformOnMonsterClosebyT()
	{
		Range = 0f;
		Montage = null;
		Bubble = null;
		BubbleRate = 0;
	}
}
