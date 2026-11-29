using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDestroyCfgT
{
	public List<TTeleControlDestroyConditionUnion> Conditions { get; set; }

	public bool StopPhysicAfterDestroyed { get; set; }

	public byte NullMask { get; set; }

	public IDestroyCfgT()
	{
		Conditions = null;
		StopPhysicAfterDestroyed = false;
		NullMask = 0;
	}
}
