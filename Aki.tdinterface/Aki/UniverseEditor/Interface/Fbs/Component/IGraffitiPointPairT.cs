using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraffitiPointPairT
{
	public IVectorInfoT SourcePos { get; set; }

	public IVectorInfoT TargetPos { get; set; }

	public float ErrorRange { get; set; }

	public IGraffitiPointPairT()
	{
		SourcePos = null;
		TargetPos = null;
		ErrorRange = 0f;
	}
}
