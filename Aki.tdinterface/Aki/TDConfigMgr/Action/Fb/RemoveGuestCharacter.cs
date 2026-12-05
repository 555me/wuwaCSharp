using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RemoveGuestCharacter : ActionParams
{
	private IRemoveGuestCharacter Instance;

	public virtual int GuestCharacterId => Instance.GuestCharacterId;

	public static RemoveGuestCharacter Create(IRemoveGuestCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RemoveGuestCharacter
		{
			Instance = instance.Value
		};
	}
}
