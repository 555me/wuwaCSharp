using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientExecEntityPrefabAction : ActionParams
{
	private IClientExecEntityPrefabAction Instance;

	private IClientModifyEntityPrefabParams? _OptionCache;

	private bool _OptionInited;

	public virtual IClientModifyEntityPrefabParams Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = IClientModifyEntityPrefabParams.Create(Instance.Option);
			return _OptionCache;
		}
	}

	public static ClientExecEntityPrefabAction Create(IClientExecEntityPrefabAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientExecEntityPrefabAction
		{
			Instance = instance.Value
		};
	}
}
