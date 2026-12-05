using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintConfigT
{
	public string EntityState { get; set; }

	public TFrequencyPaintLineOptionUnion LineType { get; set; }

	public List<IActionInfoT> SuccessActions { get; set; }

	public IFrequencyPaintConfigT()
	{
		EntityState = null;
		LineType = null;
		SuccessActions = null;
	}
}
