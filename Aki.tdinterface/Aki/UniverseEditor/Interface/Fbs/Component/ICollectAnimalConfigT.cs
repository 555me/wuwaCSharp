using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICollectAnimalConfigT
{
	public ESpecialAnimalType Type { get; set; }

	public List<ICollectAnimalPartsConfigT> PartsMap { get; set; }

	public ICollectAnimalConfigT()
	{
		Type = ESpecialAnimalType.CollectAnimal;
		PartsMap = null;
	}
}
