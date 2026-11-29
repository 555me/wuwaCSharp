using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IGameplayEntityLinkService
{
	IReadOnlyList<int> GetLinkedGroupPbDataIds(int sourcePbDataId);

	int GetLinkedGroupRootPbDataId(int sourcePbDataId);

	IReadOnlyList<ActionInfo> FilterLinkedActionList(int sourcePbDataId, IReadOnlyList<ActionInfo> actionList);

	void SyncLinkedEntityState(int sourcePbDataId, EGameplayEntityState targetState);

	(bool, IReadOnlyList<ActionInfo>)? ConsumePressureTriggerGroupChange(int sourcePbDataId);

	void OnRollbackRestore();
}
