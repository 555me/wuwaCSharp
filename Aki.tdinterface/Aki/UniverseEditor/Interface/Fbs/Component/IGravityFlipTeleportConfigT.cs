using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGravityFlipTeleportConfigT
{
	public TGravityDirectionUnion GravityDirection { get; set; }

	public IVectorInfoT SafeLocation { get; set; }

	public IGravityFlipTeleportConfigT()
	{
		GravityDirection = null;
		SafeLocation = null;
	}
}
