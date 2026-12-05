using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestSucceedBtNodeT
{
	public EBtNode Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public IFixProcessorT FixProcessor { get; set; }

	public bool _FoldedForTree { get; set; }

	public bool Disabled { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public byte NullMask { get; set; }

	public IQuestSucceedBtNodeT()
	{
		Type = EBtNode.Start;
		Id = 0;
		Desc = null;
		FixProcessor = null;
		_FoldedForTree = false;
		Disabled = false;
		FinishActions = null;
		NullMask = 0;
	}
}
