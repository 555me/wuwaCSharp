using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISlidePerformComponentT
{
	public bool Disabled { get; set; }

	public int SlideSpeed { get; set; }

	public int UpSpeed { get; set; }

	public int DownSpeed { get; set; }

	public int RailSplineEntityId { get; set; }

	public List<IExchangeSlideRailConfigT> ExchangeRailConfigs { get; set; }

	public ISlopeSlidePerformT SlidePerformConfig { get; set; }

	public byte NullMask { get; set; }

	public ISlidePerformComponentT()
	{
		Disabled = false;
		SlideSpeed = 0;
		UpSpeed = 0;
		DownSpeed = 0;
		RailSplineEntityId = 0;
		ExchangeRailConfigs = null;
		SlidePerformConfig = null;
		NullMask = 0;
	}
}
