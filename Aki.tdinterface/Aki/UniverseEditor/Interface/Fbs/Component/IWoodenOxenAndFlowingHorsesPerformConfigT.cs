using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWoodenOxenAndFlowingHorsesPerformConfigT
{
	public IVectorInfoT Offset { get; set; }

	public string Montage { get; set; }

	public IVectorInfoT RelativeRot { get; set; }

	public IWoodenOxenAndFlowingHorsesPerformConfigT()
	{
		Offset = null;
		Montage = null;
		RelativeRot = null;
	}
}
