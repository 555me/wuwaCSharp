using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IGameCurrBreakNodeEventInfoT
{
	public long BtConfigId { get; set; }

	public TBehaviorTreeType BtEditorType { get; set; }

	public int NodeId { get; set; }

	public ENodeBreakMoment BreakMoment { get; set; }

	public IGameCurrBreakNodeEventInfoT()
	{
		BtConfigId = 0L;
		BtEditorType = TBehaviorTreeType.BehaviorTreeFragment;
		NodeId = 0;
		BreakMoment = ENodeBreakMoment.Null;
	}
}
