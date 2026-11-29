using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcStandbyShowFinitelyInfoT
{
	public string Montage { get; set; }

	public IMontageIdT RegisteredMontageId { get; set; }

	public int FaceExpressionId { get; set; }

	public int Time { get; set; }

	public IIgnoreEntityIdsCollisionT IgnoreEntityCollision { get; set; }

	public byte NullMask { get; set; }

	public INpcStandbyShowFinitelyInfoT()
	{
		Montage = null;
		RegisteredMontageId = null;
		FaceExpressionId = 0;
		Time = 0;
		IgnoreEntityCollision = null;
		NullMask = 0;
	}
}
