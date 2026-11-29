using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IElementalBoxTargetRelativePosT
{
	public EElementalBoxTargetPosType Type { get; set; }

	public IVectorInfoT RelativePos { get; set; }

	public IElementalBoxTargetRelativePosT()
	{
		Type = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
		RelativePos = null;
	}
}
