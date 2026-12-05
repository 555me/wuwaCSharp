using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhalationAbilityComponentT
{
	public bool Disabled { get; set; }

	public List<IInhalationConfigT> InhalationConfigs { get; set; }

	public byte NullMask { get; set; }

	public IInhalationAbilityComponentT()
	{
		Disabled = false;
		InhalationConfigs = null;
		NullMask = 0;
	}
}
