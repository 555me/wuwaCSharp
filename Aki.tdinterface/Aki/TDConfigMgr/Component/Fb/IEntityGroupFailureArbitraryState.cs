using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityGroupFailureArbitraryState : IEntityGroupFailureCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityGroupFailureArbitraryState Instance;

	public override EEntityGroupFailureCondition Type => (EEntityGroupFailureCondition)Instance.Type;

	public virtual string State => Instance.State;

	public static IEntityGroupFailureArbitraryState Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityGroupFailureArbitraryState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityGroupFailureArbitraryState
		{
			Instance = instance.Value
		};
	}
}
