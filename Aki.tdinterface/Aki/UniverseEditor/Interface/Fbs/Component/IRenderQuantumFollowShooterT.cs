using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderQuantumFollowShooterT
{
	public ERenderSpecifiedRangeType Type { get; set; }

	public TTargetEntityUnion CenterTarget { get; set; }

	public IVectorInfoT Center { get; set; }

	public IVectorInfoT Size { get; set; }

	public IVectorInfoT Rotator { get; set; }

	public IRenderQuantumFollowShooterT()
	{
		Type = ERenderSpecifiedRangeType.FlowerBridge;
		CenterTarget = null;
		Center = null;
		Size = null;
		Rotator = null;
	}
}
