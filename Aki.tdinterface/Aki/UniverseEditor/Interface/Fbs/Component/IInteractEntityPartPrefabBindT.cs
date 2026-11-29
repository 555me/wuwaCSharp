using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractEntityPartPrefabBindT
{
	public EInteractEntityPartBindType Type { get; set; }

	public List<IInteractEntityPartPrefabOptionPointT> OptionPoints { get; set; }

	public IInteractEntityPartPrefabBindT()
	{
		Type = EInteractEntityPartBindType.Prefab;
		OptionPoints = null;
	}
}
