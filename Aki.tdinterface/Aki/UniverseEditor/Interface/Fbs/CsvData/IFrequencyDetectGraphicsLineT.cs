using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class IFrequencyDetectGraphicsLineT
{
	public string Id { get; set; }

	public bool Closed { get; set; }

	public List<IFrequencyDetectGraphicsSegmentT> Segments { get; set; }

	public IFrequencyDetectGraphicsLineT()
	{
		Id = null;
		Closed = false;
		Segments = null;
	}
}
