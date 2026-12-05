using System.Collections.Generic;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class PhotoThing
{
	public EntityPhotoBehaviorNode? BehaviorNode;

	public List<PhotoMission>? PhotoMissions;

	public EMissionGetType? Type;

	public PhotoThing(EntityPhotoBehaviorNode? behaviorNode, List<PhotoMission>? missions, EMissionGetType? type)
	{
		BehaviorNode = behaviorNode;
		PhotoMissions = missions;
		Type = type;
	}
}
