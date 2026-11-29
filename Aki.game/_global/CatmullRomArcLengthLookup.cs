using System.Collections.Generic;

public class CatmullRomArcLengthLookup : ICatmullRomArcLengthLookup
{
	public IReadOnlyList<double> ParamSamples { get; }

	public IReadOnlyList<double> CumulativeArcLengths { get; }

	public double TotalLength { get; }

	public CatmullRomArcLengthLookup(double[] paramSamples, double[] cumulativeArcLengths, double totalLength)
	{
		ParamSamples = paramSamples;
		CumulativeArcLengths = cumulativeArcLengths;
		TotalLength = totalLength;
	}
}
