using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderBeforeYourEyesSceneRevealT
{
	public ERenderSpecifiedRangeType Type { get; set; }

	public TTargetEntityUnion CenterTarget { get; set; }

	public List<IRenderStateRadiusConfigT> StateRadiusConfigs { get; set; }

	public IRenderBeforeYourEyesSceneRevealT()
	{
		Type = ERenderSpecifiedRangeType.FlowerBridge;
		CenterTarget = null;
		StateRadiusConfigs = null;
	}
}
