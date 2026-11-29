using System;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;

public class MowingRiskInstanceDungeonViewModel : InstanceDungeonViewModelBase
{
	protected override bool OnCheckInstanceUnlock(int instanceId)
	{
		return ActivityMowingRiskController.Instance.CheckInstanceUnlockByInstanceId(instanceId);
	}

	protected override TableTextArgNew? OnGetUnlockConditionTextId(int instanceId)
	{
		string instanceLockTextIdByInstanceId = ActivityMowingRiskController.Instance.GetInstanceLockTextIdByInstanceId(instanceId);
		string[] args = ActivityMowingRiskController.Instance.GetInstanceLockTextArgsByInstanceId(instanceId) ?? Array.Empty<string>();
		return new TableTextArgNew(instanceLockTextIdByInstanceId, args);
	}
}
