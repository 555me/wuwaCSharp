using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITargetGearGroupConfigT
{
	public List<int> Entitys { get; set; }

	public TTargetGearGroupSuccessConditionUnion SuccessCondition { get; set; }

	public List<TTargetGearGroupFailureConditionUnion> FailureConditions { get; set; }

	public List<ICheckGearHitT> CheckGears { get; set; }

	public TGroupFinishConfigUnion FinishConfig { get; set; }

	public byte NullMask { get; set; }

	public ITargetGearGroupConfigT()
	{
		Entitys = null;
		SuccessCondition = null;
		FailureConditions = null;
		CheckGears = null;
		FinishConfig = null;
		NullMask = 0;
	}
}
