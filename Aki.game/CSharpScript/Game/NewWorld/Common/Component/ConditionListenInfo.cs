using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Common.Component;

internal class ConditionListenInfo(IClientConditionListener conditionListener, bool checkResult)
{
	public IClientConditionListener ConditionListener = conditionListener;

	public bool CheckResult = checkResult;

	public List<int> LevelListenerIds = new List<int>();
}
