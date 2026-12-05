using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EntityTurnTo : ActionParams
{
	private IEntityTurnTo Instance;

	private Aki.TDConfigMgr.Action.IActorTurnToData _TargetCache;

	private bool _TargetInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual Aki.TDConfigMgr.Action.IActorTurnToData Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadEntityTurnTo_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual bool? UseLookAtForSmallAngle
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.UseLookAtForSmallAngle;
		}
	}

	public static EntityTurnTo Create(IEntityTurnTo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityTurnTo
		{
			Instance = instance.Value
		};
	}
}
