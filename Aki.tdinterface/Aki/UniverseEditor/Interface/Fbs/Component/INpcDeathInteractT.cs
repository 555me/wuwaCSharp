using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcDeathInteractT
{
	public IMontageIdT Montage { get; set; }

	public string MaterialDa { get; set; }

	public INpcDeathInteractT()
	{
		Montage = null;
		MaterialDa = null;
	}
}
