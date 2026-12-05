using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillStatueInteractPointT
{
	public EExploreSkillInteractType Type { get; set; }

	public float PullTime { get; set; }

	public List<string> HangingPointList { get; set; }

	public IExploreSkillStatueInteractPointT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		PullTime = 0f;
		HangingPointList = null;
	}
}
