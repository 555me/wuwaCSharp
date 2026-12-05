using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ITargetGearGroupConfig_SetValue
{
	public List<int> Entitys;

	public ITargetGearGroupSuccessContdion SuccessCondition;

	public List<ITargetGearGroupFailureCondition> FailureConditions;

	public List<ICheckGearHit>? CheckGears;

	public IGroupFinishConfig? FinishConfig;
}
