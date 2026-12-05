using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechEscortFlyT
{
	public ELeisureInteract Type { get; set; }

	public int TargetEntity { get; set; }

	public int TargetSpline { get; set; }

	public List<IMechEscortPointT> EscortPoints { get; set; }

	public IMechEscortFlyT()
	{
		Type = ELeisureInteract.CustomSkill;
		TargetEntity = 0;
		TargetSpline = 0;
		EscortPoints = null;
	}
}
