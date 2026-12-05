using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAt : ActionParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAt Instance;

	private Aki.TDConfigMgr.Action.IActorLookAtData _TargetCache;

	private bool _TargetInited;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual Aki.TDConfigMgr.Action.IActorLookAtData Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadIActorLookAt_Target(Instance);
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

	public virtual float? LookAtSpeedRate
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.LookAtSpeedRate;
		}
	}

	public static IActorLookAt Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAt
		{
			Instance = instance.Value
		};
	}
}
