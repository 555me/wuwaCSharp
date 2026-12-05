using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcStandbyShowLooplyT
{
	public ENpcStandbyShowMode Type { get; set; }

	public List<INpcLookAtConfigT> LookAtConfigs { get; set; }

	public string Montage { get; set; }

	public IMontageIdT RegisteredMontageId { get; set; }

	public int FaceExpressionId { get; set; }

	public IIgnoreEntityIdsCollisionT IgnoreEntityCollision { get; set; }

	public bool SetFadeInTimeToZero { get; set; }

	public byte NullMask { get; set; }

	public INpcStandbyShowLooplyT()
	{
		Type = ENpcStandbyShowMode.Finite;
		LookAtConfigs = null;
		Montage = null;
		RegisteredMontageId = null;
		FaceExpressionId = 0;
		IgnoreEntityCollision = null;
		SetFadeInTimeToZero = false;
		NullMask = 0;
	}
}
