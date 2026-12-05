using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TeleportToLatestResetPoint : ActionParams
{
	private ITeleportToLatestResetPoint Instance;

	private ITeleportToLatestResetPointDirectly? _OptionCache;

	private bool _OptionInited;

	public virtual ITeleportToLatestResetPointDirectly Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ITeleportToLatestResetPointDirectly.Create(Instance.Option);
			return _OptionCache;
		}
	}

	public static TeleportToLatestResetPoint Create(ITeleportToLatestResetPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TeleportToLatestResetPoint
		{
			Instance = instance.Value
		};
	}
}
