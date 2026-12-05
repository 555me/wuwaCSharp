using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcStandbyShowFinitelyT
{
	public ENpcStandbyShowMode Type { get; set; }

	public List<INpcLookAtConfigT> LookAtConfigs { get; set; }

	public ENpcStandbyShowFinitelyPlayMode PlayMode { get; set; }

	public List<INpcStandbyShowFinitelyInfoT> Montages { get; set; }

	public byte NullMask { get; set; }

	public INpcStandbyShowFinitelyT()
	{
		Type = ENpcStandbyShowMode.Finite;
		LookAtConfigs = null;
		PlayMode = ENpcStandbyShowFinitelyPlayMode.Randomly;
		Montages = null;
		NullMask = 0;
	}
}
