using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterRandomMovieCameraT
{
	public EMovieCameraType Type { get; set; }

	public List<string> RowNames { get; set; }

	public IEnterRandomMovieCameraT()
	{
		Type = EMovieCameraType.Common;
		RowNames = null;
	}
}
