using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillGraffitiPuzzle_SetValue
{
	public EExploreSkillInteractType Type;

	public List<IGraffitiPointPair> PointPairs;

	public float AlignDuration;

	public List<int> HighlightEntityIds;

	public int HighlightTag;

	public List<ActionInfo> Actions;
}
