using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoPullRodT
{
	public EWuWaGoEntityType Type { get; set; }

	public List<IWuWaGoInteractStateActionT> InteractConfig { get; set; }

	public IWuWaGoPullRodT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		InteractConfig = null;
	}
}
