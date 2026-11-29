using System.Collections.Generic;

namespace CSharpScript.Launcher.BaseConfig;

public class IUdpRegion
{
	public List<IUdpProbe> Probe;

	public int ProbeInterval;

	public bool ProbeOpen;
}
