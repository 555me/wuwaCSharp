using System.Collections.Generic;

public interface IBezierArcLengthLookup
{
	IReadOnlyList<double> ParamSamples { get; }

	IReadOnlyList<double> CumulativeArcLengths { get; }

	double TotalLength { get; }
}
