using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISuccessConditionSameSpecificState : ITargetGearGroupSuccessContdion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISuccessConditionSameSpecificState Instance;

	public override ETargetGearGroupSuccessCondition Type => (ETargetGearGroupSuccessCondition)Instance.Type;

	public virtual string State => Instance.State;

	public static ISuccessConditionSameSpecificState Create(Aki.UniverseEditor.Interface.Fbs.Component.ISuccessConditionSameSpecificState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISuccessConditionSameSpecificState
		{
			Instance = instance.Value
		};
	}
}
