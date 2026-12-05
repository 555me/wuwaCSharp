using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoSaveGridT
{
	public EWuWaGoEntityType Type { get; set; }

	public IWuWaGoGridLinkDataT LinkData { get; set; }

	public List<TWuWaGoHintStepUnion> HintSteps { get; set; }

	public byte NullMask { get; set; }

	public IWuWaGoSaveGridT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		LinkData = new IWuWaGoGridLinkDataT();
		HintSteps = null;
		NullMask = 0;
	}
}
