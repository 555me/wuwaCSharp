using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetStateMachineBlendAnimType : IBlendAnimTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetStateMachineBlendAnimType Instance;

	public override EBlendAnimType Type => (EBlendAnimType)Instance.Type;

	public virtual EBlendAnimState State => (EBlendAnimState)Instance.State;

	public static ISetStateMachineBlendAnimType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetStateMachineBlendAnimType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetStateMachineBlendAnimType
		{
			Instance = instance.Value
		};
	}
}
