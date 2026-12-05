using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRepeaterBtNodeT
{
	public EBtNode Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public IFixProcessorT FixProcessor { get; set; }

	public bool _FoldedForTree { get; set; }

	public bool Disabled { get; set; }

	public TBtNodeUnion Child { get; set; }

	public int MaxRepeatTimes { get; set; }

	public IConditionGroupT ExitCondition { get; set; }

	public byte NullMask { get; set; }

	public IRepeaterBtNodeT()
	{
		Type = EBtNode.Start;
		Id = 0;
		Desc = null;
		FixProcessor = null;
		_FoldedForTree = false;
		Disabled = false;
		Child = null;
		MaxRepeatTimes = 0;
		ExitCondition = null;
		NullMask = 0;
	}
}
