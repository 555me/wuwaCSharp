using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtUnLock : IActorLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtUnLock Instance;

	public override EActorLookAtMode Type => (EActorLookAtMode)Instance.Type;

	public static IActorLookAtUnLock Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtUnLock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtUnLock
		{
			Instance = instance.Value
		};
	}
}
