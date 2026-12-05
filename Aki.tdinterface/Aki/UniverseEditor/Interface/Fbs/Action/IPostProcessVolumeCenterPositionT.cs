using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostProcessVolumeCenterPositionT
{
	public EMpcEffectParamType Type { get; set; }

	public IVectorInfoT Position { get; set; }

	public IPostProcessVolumeCenterPositionT()
	{
		Type = EMpcEffectParamType.PostProcessVolumeCenterPosition;
		Position = null;
	}
}
