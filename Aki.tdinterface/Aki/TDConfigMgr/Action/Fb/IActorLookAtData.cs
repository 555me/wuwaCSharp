using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtData Instance;

	public virtual EActorLookAtMode Type => (EActorLookAtMode)Instance.Type;

	public static IActorLookAtData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtData
		{
			Instance = instance.Value
		};
	}
}
