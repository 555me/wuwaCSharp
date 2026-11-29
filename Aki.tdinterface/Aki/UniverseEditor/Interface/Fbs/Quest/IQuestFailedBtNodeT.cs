using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedBtNodeT
{
	public EBtNode Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public IFixProcessorT FixProcessor { get; set; }

	public bool _FoldedForTree { get; set; }

	public bool Disabled { get; set; }

	public bool ReturnTempSavePointFirst { get; set; }

	public bool AutoFailed { get; set; }

	public IQuestFailedConditionT FailedCondition { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public bool EndAfterQuestFailed { get; set; }

	public byte NullMask { get; set; }

	public IQuestFailedBtNodeT()
	{
		Type = EBtNode.Start;
		Id = 0;
		Desc = null;
		FixProcessor = null;
		_FoldedForTree = false;
		Disabled = false;
		ReturnTempSavePointFirst = false;
		AutoFailed = false;
		FailedCondition = null;
		FinishActions = null;
		EndAfterQuestFailed = false;
		NullMask = 0;
	}
}
