using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IRunningConditionDataT
{
	public int RequestId { get; set; }

	public List<bool> Result { get; set; }

	public IRunningConditionDataT()
	{
		RequestId = 0;
		Result = null;
	}
}
