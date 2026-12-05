using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractEntityPartModelBindT
{
	public EInteractEntityPartBindType Type { get; set; }

	public List<IInteractEntityPartModelOptionPointT> OptionPoints { get; set; }

	public IInteractEntityPartModelBindT()
	{
		Type = EInteractEntityPartBindType.Prefab;
		OptionPoints = null;
	}
}
