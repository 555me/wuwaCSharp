using System.Collections.Generic;

public interface ICatmullRomArcLengthLookup
{
	IReadOnlyList<double> ParamSamples { get; }

	IReadOnlyList<double> CumulativeArcLengths { get; }

	double TotalLength { get; }
}
