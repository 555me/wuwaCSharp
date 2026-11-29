using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintComponentT
{
	public bool Disabled { get; set; }

	public bool EnableGuide { get; set; }

	public List<TFrequencyPaintRangeUnion> Ranges { get; set; }

	public List<IFrequencyPaintConfigT> PaintConfigs { get; set; }

	public byte NullMask { get; set; }

	public IFrequencyPaintComponentT()
	{
		Disabled = false;
		EnableGuide = false;
		Ranges = null;
		PaintConfigs = null;
		NullMask = 0;
	}
}
