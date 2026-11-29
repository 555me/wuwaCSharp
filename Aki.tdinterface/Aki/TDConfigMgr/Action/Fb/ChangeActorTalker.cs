using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeActorTalker : ActionParams
{
	private IChangeActorTalker Instance;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual int Talker => Instance.Talker;

	public static ChangeActorTalker Create(IChangeActorTalker? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeActorTalker
		{
			Instance = instance.Value
		};
	}
}
