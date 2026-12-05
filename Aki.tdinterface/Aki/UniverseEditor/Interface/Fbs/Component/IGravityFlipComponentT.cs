using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGravityFlipComponentT
{
	public bool Disabled { get; set; }

	public List<IGravityFlipConfigT> Config { get; set; }

	public EGravityFlipType DefaultGravity { get; set; }

	public byte NullMask { get; set; }

	public IGravityFlipComponentT()
	{
		Disabled = false;
		Config = null;
		DefaultGravity = EGravityFlipType.None;
		NullMask = 0;
	}
}
