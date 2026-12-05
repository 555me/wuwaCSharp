using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ModifyEntityDecoration : ActionParams
{
	private IModifyEntityDecoration Instance;

	private Aki.TDConfigMgr.Action.IEntityDecorationConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual Aki.TDConfigMgr.Action.IEntityDecorationConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadModifyEntityDecoration_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ModifyEntityDecoration Create(IModifyEntityDecoration? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ModifyEntityDecoration
		{
			Instance = instance.Value
		};
	}
}
