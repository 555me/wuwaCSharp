using System;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

public struct FloroRanchPhaseTargetViewParam
{
	public FloroRanchStageStart StageStartData;

	public Func<UniTask> CloseCallback;
}
