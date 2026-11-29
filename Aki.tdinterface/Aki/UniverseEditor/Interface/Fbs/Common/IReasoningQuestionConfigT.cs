using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IReasoningQuestionConfigT
{
	public int QuestionId { get; set; }

	public List<IReasoningResultConfigT> ResultConfigs { get; set; }

	public IReasoningQuestionConfigT()
	{
		QuestionId = 0;
		ResultConfigs = null;
	}
}
