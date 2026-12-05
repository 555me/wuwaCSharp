using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRotatorComponent2T
{
	public bool Disabled { get; set; }

	public List<IStateRotationConfigT> Config { get; set; }

	public byte NullMask { get; set; }

	public IRotatorComponent2T()
	{
		Disabled = false;
		Config = null;
		NullMask = 0;
	}
}
