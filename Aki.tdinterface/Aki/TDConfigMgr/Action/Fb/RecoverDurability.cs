using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RecoverDurability : ActionParams
{
	private IRecoverDurability Instance;

	public virtual int EntityId => Instance.EntityId;

	public static RecoverDurability Create(IRecoverDurability? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RecoverDurability
		{
			Instance = instance.Value
		};
	}
}
