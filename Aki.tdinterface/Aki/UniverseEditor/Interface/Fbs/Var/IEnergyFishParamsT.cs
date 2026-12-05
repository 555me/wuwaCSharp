using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IEnergyFishParamsT
{
	public EParamsPreset Type { get; set; }

	public List<IEnergyFishStateConfigT> Configs { get; set; }

	public IEnergyFishParamsT()
	{
		Type = EParamsPreset.Decal;
		Configs = null;
	}
}
