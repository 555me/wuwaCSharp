using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcStandbyShowModeT
{
	public ENpcStandbyShowMode Type { get; set; }

	public List<INpcLookAtConfigT> LookAtConfigs { get; set; }

	public byte NullMask { get; set; }

	public INpcStandbyShowModeT()
	{
		Type = ENpcStandbyShowMode.Finite;
		LookAtConfigs = null;
		NullMask = 0;
	}
}
