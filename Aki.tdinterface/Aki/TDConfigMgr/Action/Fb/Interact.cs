using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Interact : ActionParams
{
	private IInteract Instance;

	public virtual int Who => Instance.Who;

	public virtual string Param => Instance.Param;

	public static Interact Create(IInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Interact
		{
			Instance = instance.Value
		};
	}
}
