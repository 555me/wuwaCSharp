using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExchangeSlideRailConfigT
{
	public int MaxExchangeDistance { get; set; }

	public int MaxExchangeHigh { get; set; }

	public List<INextSlideRailT> NextRails { get; set; }

	public byte NullMask { get; set; }

	public IExchangeSlideRailConfigT()
	{
		MaxExchangeDistance = 0;
		MaxExchangeHigh = 0;
		NextRails = null;
		NullMask = 0;
	}
}
