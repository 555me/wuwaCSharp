public class MotorTechTreeNode
{
	public int NodeId { get; set; }

	public int TreeType { get; set; }

	public int[] PreNodeIds { get; set; }

	public int NodeLevel { get; set; }

	public int CurrentValue { get; set; }

	public int TargetValue { get; set; }

	public EMotorTechTreeNodeStatus Status { get; set; } = EMotorTechTreeNodeStatus.Lock;

	public MotorTechTreeNode(int nodeId, int treeType, int[] preNodeIds)
	{
		NodeId = nodeId;
		TreeType = treeType;
		PreNodeIds = preNodeIds;
	}
}
