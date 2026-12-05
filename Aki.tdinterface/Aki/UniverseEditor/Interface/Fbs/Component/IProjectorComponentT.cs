using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProjectorComponentT
{
	public bool Disabled { get; set; }

	public int ProjectorPatternId { get; set; }

	public float RotationSpeed { get; set; }

	public float DragRotationCoefficient { get; set; }

	public List<IVectorInfoT> RotationTargetAngles { get; set; }

	public float MatchTolerance { get; set; }

	public int BackgroundEntityId { get; set; }

	public byte NullMask { get; set; }

	public IProjectorComponentT()
	{
		Disabled = false;
		ProjectorPatternId = 0;
		RotationSpeed = 0f;
		DragRotationCoefficient = 0f;
		RotationTargetAngles = null;
		MatchTolerance = 0f;
		BackgroundEntityId = 0;
		NullMask = 0;
	}
}
