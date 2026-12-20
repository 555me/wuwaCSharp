using System.Collections.Generic;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class PhotoThing
{
	public EntityPhotoBehaviorNode? BehaviorNode;

	public List<PhotoMission>? PhotoMissions;

	public EMissionGetType? Type;

	public int RangeEntity;

	public int CollectOrder;

	public PhotoThing(EntityPhotoBehaviorNode? behaviorNode, List<PhotoMission>? missions, EMissionGetType? type, int rangeEntity)
	{
		BehaviorNode = behaviorNode;
		PhotoMissions = missions;
		Type = type;
		RangeEntity = rangeEntity;
	}
}
