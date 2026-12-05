using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcHitShowT
{
	public string HitMontage { get; set; }

	public IBubbleIndexT HitBubble { get; set; }

	public int BubbleRate { get; set; }

	public INpcHitShowT()
	{
		HitMontage = null;
		HitBubble = null;
		BubbleRate = 0;
	}
}
