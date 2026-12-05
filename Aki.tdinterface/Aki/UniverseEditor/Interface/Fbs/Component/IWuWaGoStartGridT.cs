using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoStartGridT
{
	public EWuWaGoEntityType Type { get; set; }

	public IWuWaGoGridLinkDataT LinkData { get; set; }

	public List<TWuWaGoHintStepUnion> HintSteps { get; set; }

	public byte NullMask { get; set; }

	public IWuWaGoStartGridT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		LinkData = new IWuWaGoGridLinkDataT();
		HintSteps = null;
		NullMask = 0;
	}
}
