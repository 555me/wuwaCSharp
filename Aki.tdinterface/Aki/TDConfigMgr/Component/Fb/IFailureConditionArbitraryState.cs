using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFailureConditionArbitraryState : ITargetGearGroupFailureCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFailureConditionArbitraryState Instance;

	public override ETargetGearGroupFailureCondition Type => (ETargetGearGroupFailureCondition)Instance.Type;

	public virtual string State => Instance.State;

	public static IFailureConditionArbitraryState Create(Aki.UniverseEditor.Interface.Fbs.Component.IFailureConditionArbitraryState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFailureConditionArbitraryState
		{
			Instance = instance.Value
		};
	}
}
