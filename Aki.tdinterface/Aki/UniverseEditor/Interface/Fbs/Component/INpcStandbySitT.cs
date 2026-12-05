using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcStandbySitT
{
	public ENpcStandbyShowMode Type { get; set; }

	public List<INpcLookAtConfigT> LookAtConfigs { get; set; }

	public string Montage { get; set; }

	public IMontageIdT RegisteredMontageId { get; set; }

	public int FaceExpressionId { get; set; }

	public int PosEntityId { get; set; }

	public byte NullMask { get; set; }

	public INpcStandbySitT()
	{
		Type = ENpcStandbyShowMode.Finite;
		LookAtConfigs = null;
		Montage = null;
		RegisteredMontageId = null;
		FaceExpressionId = 0;
		PosEntityId = 0;
		NullMask = 0;
	}
}
