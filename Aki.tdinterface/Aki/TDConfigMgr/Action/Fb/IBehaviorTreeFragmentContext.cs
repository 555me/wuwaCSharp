using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBehaviorTreeFragmentContext : IVarContext
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBehaviorTreeFragmentContext Instance;

	public override EVarContext Type => (EVarContext)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IBehaviorTreeFragmentContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IBehaviorTreeFragmentContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBehaviorTreeFragmentContext
		{
			Instance = instance.Value
		};
	}
}
