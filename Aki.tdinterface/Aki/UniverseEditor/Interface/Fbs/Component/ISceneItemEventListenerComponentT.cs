using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemEventListenerComponentT
{
	public bool Disabled { get; set; }

	public List<ISceneItemEventConfigT> Events { get; set; }

	public byte NullMask { get; set; }

	public ISceneItemEventListenerComponentT()
	{
		Disabled = false;
		Events = null;
		NullMask = 0;
	}
}
