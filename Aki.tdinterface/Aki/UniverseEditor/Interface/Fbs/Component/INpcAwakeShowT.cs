using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcAwakeShowT
{
	public IMontageIdT RegisteredMontageId { get; set; }

	public string MaterialDa { get; set; }

	public INpcAwakeShowT()
	{
		RegisteredMontageId = null;
		MaterialDa = null;
	}
}
