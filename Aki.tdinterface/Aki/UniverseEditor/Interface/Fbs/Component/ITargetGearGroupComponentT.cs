using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITargetGearGroupComponentT
{
	public bool Disabled { get; set; }

	public string Type { get; set; }

	public List<ITargetGearGroupConfigT> GroupConfigs { get; set; }

	public byte NullMask { get; set; }

	public ITargetGearGroupComponentT()
	{
		Disabled = false;
		Type = null;
		GroupConfigs = null;
		NullMask = 0;
	}
}
