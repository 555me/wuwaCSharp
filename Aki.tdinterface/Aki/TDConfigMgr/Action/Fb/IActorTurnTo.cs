using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorTurnTo : ActionParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnTo Instance;

	private Aki.TDConfigMgr.Action.IActorTurnToData _TargetCache;

	private bool _TargetInited;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual Aki.TDConfigMgr.Action.IActorTurnToData Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadIActorTurnTo_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual bool? UseLookAtForSmallAngle
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.UseLookAtForSmallAngle;
		}
	}

	public virtual bool? UpdatePosCache
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.UpdatePosCache;
		}
	}

	public static IActorTurnTo Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnTo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorTurnTo
		{
			Instance = instance.Value
		};
	}
}
