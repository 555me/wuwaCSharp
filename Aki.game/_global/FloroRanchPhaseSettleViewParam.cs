using System;
using Aki.Protocol;

public struct FloroRanchPhaseSettleViewParam
{
	public FloroRanchStageEnd StageEndData;

	public Action<bool> CloseCallback;
}
