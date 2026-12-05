using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class PhotoMission
{
	public EntityPhotoBehaviorNode? Node;

	public EEntityMissionType? ItsMissionType;

	public bool IsFinished;

	public int? EntityId;

	public string Description = "";

	public bool IsOptional;

	public bool? IsOptionalFinished;

	public PhotoMission(EntityPhotoBehaviorNode? node, EEntityMissionType? type, bool bFinished, int? entityId, string desc, bool bOptional)
	{
		Node = node;
		ItsMissionType = type;
		IsFinished = bFinished;
		EntityId = entityId;
		Description = desc;
		IsOptional = bOptional;
		if (IsOptional)
		{
			IsOptionalFinished = false;
		}
	}
}
