using System.Collections.Generic;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree;

public class BehaviorTreeTagContainer
{
	protected const string DEFAULET_REASON = "";

	private readonly Dictionary<EBehaviorTreeTag, HashSet<string>> Tags = new Dictionary<EBehaviorTreeTag, HashSet<string>>();

	public virtual void AddTag(EBehaviorTreeTag tag, string reason = "")
	{
		if (!Tags.TryGetValue(tag, out HashSet<string> value))
		{
			value = (Tags[tag] = new HashSet<string>());
		}
		value.Add(reason);
	}

	public virtual void RemoveTag(EBehaviorTreeTag tag, string reason = "")
	{
		if (Tags.TryGetValue(tag, out HashSet<string> value))
		{
			value.Remove(reason);
			if (value.Count == 0)
			{
				Tags.Remove(tag);
			}
		}
	}

	public bool ContainTag(EBehaviorTreeTag tag)
	{
		return Tags.ContainsKey(tag);
	}
}
