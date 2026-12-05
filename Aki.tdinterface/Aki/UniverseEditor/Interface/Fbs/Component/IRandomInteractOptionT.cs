using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRandomInteractOptionT
{
	public int Weight { get; set; }

	public IInteractOptionT Option { get; set; }

	public IRandomInteractOptionT()
	{
		Weight = 0;
		Option = null;
	}
}
