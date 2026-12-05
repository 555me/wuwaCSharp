using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IHideRangeSourceT
{
	public TBehaviorTreeType TreeType { get; set; }

	public int TreeId { get; set; }

	public int LevelId { get; set; }

	public int NodeId { get; set; }

	public int ActionId { get; set; }

	public byte NullMask { get; set; }

	public IHideRangeSourceT()
	{
		TreeType = TBehaviorTreeType.BehaviorTreeFragment;
		TreeId = 0;
		LevelId = 0;
		NodeId = 0;
		ActionId = 0;
		NullMask = 0;
	}
}
