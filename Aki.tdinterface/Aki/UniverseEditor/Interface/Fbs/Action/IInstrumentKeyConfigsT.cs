using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInstrumentKeyConfigsT
{
	public List<IInstrumentKeyAttributeT> Grids { get; set; }

	public IInstrumentBoardSizeT BoardSize { get; set; }

	public IInstrumentKeyConfigsT()
	{
		Grids = null;
		BoardSize = null;
	}
}
