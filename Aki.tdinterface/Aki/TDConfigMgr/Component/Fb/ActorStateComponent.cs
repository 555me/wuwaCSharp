using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ActorStateComponent : IComponentBase
{
	private IActorStateComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual string InitState => Instance.InitState;

	public static ActorStateComponent Create(IActorStateComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ActorStateComponent
		{
			Instance = instance.Value
		};
	}
}
