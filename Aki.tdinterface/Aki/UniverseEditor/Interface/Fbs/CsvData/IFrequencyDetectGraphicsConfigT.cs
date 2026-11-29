using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class IFrequencyDetectGraphicsConfigT
{
	public IFrequencyDetectGraphicsConfig_CanvasT Canvas { get; set; }

	public List<IFrequencyDetectGraphicsLineT> Lines { get; set; }

	public IFrequencyDetectGraphicsConfigT()
	{
		Canvas = null;
		Lines = null;
	}
}
