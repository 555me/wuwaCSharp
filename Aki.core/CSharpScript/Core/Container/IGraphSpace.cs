namespace CSharpScript.Core.Container;

public interface IGraphSpace<TVec>
{
	double DistSquared(TVec a, TVec b);

	double DistSquaredPointToSegment(TVec point, TVec segmentStart, TVec segmentEnd);
}
