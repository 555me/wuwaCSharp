using System.Collections.Generic;

public class BezierArcLengthLookup : IBezierArcLengthLookup
{
	public IReadOnlyList<double> ParamSamples { get; }

	public IReadOnlyList<double> CumulativeArcLengths { get; }

	public double TotalLength { get; }

	public BezierArcLengthLookup(double[] paramSamples, double[] cumulativeArcLengths, double totalLength)
	{
		ParamSamples = paramSamples;
		CumulativeArcLengths = cumulativeArcLengths;
		TotalLength = totalLength;
	}
}
