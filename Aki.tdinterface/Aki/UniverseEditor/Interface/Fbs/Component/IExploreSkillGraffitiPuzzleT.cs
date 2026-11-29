using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillGraffitiPuzzleT
{
	public EExploreSkillInteractType Type { get; set; }

	public List<IGraffitiPointPairT> PointPairs { get; set; }

	public float AlignDuration { get; set; }

	public List<int> HighlightEntityIds { get; set; }

	public int HighlightTag { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IExploreSkillGraffitiPuzzleT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		PointPairs = null;
		AlignDuration = 0f;
		HighlightEntityIds = null;
		HighlightTag = 0;
		Actions = null;
	}
}
