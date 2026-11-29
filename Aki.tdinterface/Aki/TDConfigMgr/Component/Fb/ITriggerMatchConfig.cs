using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITriggerMatchConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITriggerMatchConfig Instance;

	private Aki.TDConfigMgr.Component.IEntityMatchConfig _EntityMatchCache;

	private bool _EntityMatchInited;

	public virtual Aki.TDConfigMgr.Component.IEntityMatchConfig EntityMatch
	{
		get
		{
			if (_EntityMatchInited)
			{
				return _EntityMatchCache;
			}
			_EntityMatchInited = true;
			_EntityMatchCache = ComponentReadHelper.ReadITriggerMatchConfig_EntityMatch(Instance);
			return _EntityMatchCache;
		}
	}

	public virtual int? EntityMatchCount
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EntityMatchCount;
		}
	}

	public static ITriggerMatchConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ITriggerMatchConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggerMatchConfig
		{
			Instance = instance.Value
		};
	}
}
