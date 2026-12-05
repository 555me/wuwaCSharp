using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RotatorEntity : ActionParams
{
	private IRotatorEntity Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _EntityCache;

	private bool _EntityInited;

	public virtual Aki.TDConfigMgr.Action.ITargetEntityType Entity
	{
		get
		{
			if (_EntityInited)
			{
				return _EntityCache;
			}
			_EntityInited = true;
			_EntityCache = ActionReadHelper.ReadRotatorEntity_Entity(Instance);
			return _EntityCache;
		}
	}

	public static RotatorEntity Create(IRotatorEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RotatorEntity
		{
			Instance = instance.Value
		};
	}
}
