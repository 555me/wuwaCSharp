using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionListenerComponentT
{
	public bool Disabled { get; set; }

	public List<ICondtionListenerT> Listeners { get; set; }

	public byte NullMask { get; set; }

	public IConditionListenerComponentT()
	{
		Disabled = false;
		Listeners = null;
		NullMask = 0;
	}
}
