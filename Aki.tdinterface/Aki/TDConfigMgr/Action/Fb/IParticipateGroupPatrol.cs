using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IParticipateGroupPatrol : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IParticipateGroupPatrol Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int GroupAiEntityId => Instance.GroupAiEntityId;

	public static IParticipateGroupPatrol Create(Aki.UniverseEditor.Interface.Fbs.Action.IParticipateGroupPatrol? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IParticipateGroupPatrol
		{
			Instance = instance.Value
		};
	}
}
