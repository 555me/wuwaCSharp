using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineMonsterStateT
{
	public int MonsterEntityId { get; set; }

	public ITransformT Transform { get; set; }

	public List<int> Attributes { get; set; }

	public List<int> Buffs { get; set; }

	public List<long> BuffIds { get; set; }

	public List<string> Tags { get; set; }

	public IShowTimelineMonsterStateT()
	{
		MonsterEntityId = 0;
		Transform = null;
		Attributes = null;
		Buffs = null;
		BuffIds = null;
		Tags = null;
	}
}
