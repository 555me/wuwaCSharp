using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IClientConditionListenerComponentT
{
	public bool Disabled { get; set; }

	public List<IClientConditionListenerT> Listeners { get; set; }

	public byte NullMask { get; set; }

	public IClientConditionListenerComponentT()
	{
		Disabled = false;
		Listeners = null;
		NullMask = 0;
	}
}
