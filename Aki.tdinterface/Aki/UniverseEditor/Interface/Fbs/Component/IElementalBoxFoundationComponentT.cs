using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalBoxFoundationComponentT
{
	public bool Disabled { get; set; }

	public EElementalType ElementalType { get; set; }

	public int MaxCarryRange { get; set; }

	public int InitialActiveElementalBoxId { get; set; }

	public int LoopTeleportMappingFoundationId { get; set; }

	public List<IActionInfoT> OnObtainNucleusActions { get; set; }

	public List<IActionInfoT> OnReturnNucleusActions { get; set; }

	public byte NullMask { get; set; }

	public IElementalBoxFoundationComponentT()
	{
		Disabled = false;
		ElementalType = EElementalType.Fire;
		MaxCarryRange = 0;
		InitialActiveElementalBoxId = 0;
		LoopTeleportMappingFoundationId = 0;
		OnObtainNucleusActions = null;
		OnReturnNucleusActions = null;
		NullMask = 0;
	}
}
