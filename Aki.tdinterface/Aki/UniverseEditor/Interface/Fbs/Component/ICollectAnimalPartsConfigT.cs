using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICollectAnimalPartsConfigT
{
	public ECollectAnimalPartSlot Slot { get; set; }

	public string Skeleton { get; set; }

	public int CollectEntity { get; set; }

	public ICollectAnimalPartsConfigT()
	{
		Slot = ECollectAnimalPartSlot.Slot0;
		Skeleton = null;
		CollectEntity = 0;
	}
}
