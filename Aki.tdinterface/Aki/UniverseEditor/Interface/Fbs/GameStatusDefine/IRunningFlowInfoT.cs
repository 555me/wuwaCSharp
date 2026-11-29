using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IRunningFlowInfoT
{
	public bool IsPlaying { get; set; }

	public List<Record_Int_EActionStateT> ActionInfo { get; set; }

	public IRunningFlowInfoT()
	{
		IsPlaying = false;
		ActionInfo = null;
	}
}
