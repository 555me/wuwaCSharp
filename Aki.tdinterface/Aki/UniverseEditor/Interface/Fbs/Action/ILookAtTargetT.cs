using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILookAtTargetT
{
	public EDefaultLookAtType Type { get; set; }

	public List<INpcLookAtConfigT> LookAtConfigs { get; set; }

	public ILookAtTargetT()
	{
		Type = EDefaultLookAtType.LookAtBubbleEntity;
		LookAtConfigs = null;
	}
}
