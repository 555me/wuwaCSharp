using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class UnlockSystemItem : ActionParams
{
	private IUnlockSystemItem Instance;

	private Aki.TDConfigMgr.Action.IUnlockSystemItemType _SystemOptionCache;

	private bool _SystemOptionInited;

	public virtual Aki.TDConfigMgr.Action.IUnlockSystemItemType SystemOption
	{
		get
		{
			if (_SystemOptionInited)
			{
				return _SystemOptionCache;
			}
			_SystemOptionInited = true;
			_SystemOptionCache = ActionReadHelper.ReadUnlockSystemItem_SystemOption(Instance);
			return _SystemOptionCache;
		}
	}

	public static UnlockSystemItem Create(IUnlockSystemItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new UnlockSystemItem
		{
			Instance = instance.Value
		};
	}
}
