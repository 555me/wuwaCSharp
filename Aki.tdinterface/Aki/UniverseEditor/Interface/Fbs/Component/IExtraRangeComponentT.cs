using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExtraRangeComponentT
{
	public bool Disabled { get; set; }

	public List<ISunSpiritBlockExtraRangeT> ExtraRangeConfigs { get; set; }

	public byte NullMask { get; set; }

	public IExtraRangeComponentT()
	{
		Disabled = false;
		ExtraRangeConfigs = null;
		NullMask = 0;
	}
}
