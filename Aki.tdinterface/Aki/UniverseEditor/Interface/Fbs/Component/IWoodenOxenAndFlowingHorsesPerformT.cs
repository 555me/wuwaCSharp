using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWoodenOxenAndFlowingHorsesPerformT
{
	public EVehicleType Type { get; set; }

	public string Montage { get; set; }

	public IWoodenOxenAndFlowingHorsesPerformConfigT MountPerformLeft { get; set; }

	public IWoodenOxenAndFlowingHorsesPerformConfigT MountPerformRight { get; set; }

	public IWoodenOxenAndFlowingHorsesPerformConfigT DismountPerformLeft { get; set; }

	public IWoodenOxenAndFlowingHorsesPerformConfigT DismountPerformRight { get; set; }

	public IWoodenOxenAndFlowingHorsesPerformT()
	{
		Type = EVehicleType.Gongduola;
		Montage = null;
		MountPerformLeft = null;
		MountPerformRight = null;
		DismountPerformLeft = null;
		DismountPerformRight = null;
	}
}
