using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICatapultT
{
	public ELeisureInteract Type { get; set; }

	public ICatapultParamT Param { get; set; }

	public TCommonTargetUnion Target { get; set; }

	public ICatapultT()
	{
		Type = ELeisureInteract.CustomSkill;
		Param = null;
		Target = null;
	}
}
