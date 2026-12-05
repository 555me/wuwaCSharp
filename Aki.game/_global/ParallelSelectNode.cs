using Aki.TDConfigMgr.Quest;

public class ParallelSelectNode : LogicNodeBase
{
	public override EBtNode NodeType => (EBtNode)8;

	public ParallelSelectNode(int nodeId)
		: base(nodeId)
	{
	}
}
