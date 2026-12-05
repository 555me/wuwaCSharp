using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IParallaxPointPairT
{
	public IVectorInfoT SourcePos { get; set; }

	public IVectorInfoT TargetPos { get; set; }

	public float ErrorRange { get; set; }

	public byte NullMask { get; set; }

	public IParallaxPointPairT()
	{
		SourcePos = null;
		TargetPos = null;
		ErrorRange = 0f;
		NullMask = 0;
	}
}
