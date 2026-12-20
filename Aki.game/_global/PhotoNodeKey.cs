using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public readonly record struct PhotoNodeKey(long TreeIncId, int NodeId)
{
	public static PhotoNodeKey Create(EntityPhotoBehaviorNode node)
	{
		return new PhotoNodeKey(node.TreeIncId, node.NodeId);
	}
}
