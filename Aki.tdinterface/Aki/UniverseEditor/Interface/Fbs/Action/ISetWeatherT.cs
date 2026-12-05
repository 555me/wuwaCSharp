using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetWeatherT
{
	public int WeatherId { get; set; }

	public List<int> AreaIds { get; set; }

	public byte NullMask { get; set; }

	public ISetWeatherT()
	{
		WeatherId = 0;
		AreaIds = null;
		NullMask = 0;
	}
}
