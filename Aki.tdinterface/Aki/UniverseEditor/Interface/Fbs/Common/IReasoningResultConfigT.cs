using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IReasoningResultConfigT
{
	public List<int> ClueCombination { get; set; }

	public List<string> ReasoningStateId { get; set; }

	public List<string> ResultDesc { get; set; }

	public int NextQuestionId { get; set; }

	public int CaseProgressId { get; set; }

	public int EndingId { get; set; }

	public byte NullMask { get; set; }

	public IReasoningResultConfigT()
	{
		ClueCombination = null;
		ReasoningStateId = null;
		ResultDesc = null;
		NextQuestionId = 0;
		CaseProgressId = 0;
		EndingId = 0;
		NullMask = 0;
	}
}
