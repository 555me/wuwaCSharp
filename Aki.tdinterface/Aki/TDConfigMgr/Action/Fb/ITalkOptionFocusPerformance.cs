using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionFocusPerformance
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionFocusPerformance Instance;

	private ICameraTransitionFromCurrent? _CameraMotionCache;

	private bool _CameraMotionInited;

	private List<IActorLookAt>? _ActorLookAtArrayCache;

	private bool _ActorLookAtArrayInited;

	public virtual float CooldownTime => Instance.CooldownTime;

	public virtual ICameraTransitionFromCurrent? CameraMotion
	{
		get
		{
			if (_CameraMotionInited)
			{
				return _CameraMotionCache;
			}
			_CameraMotionInited = true;
			_CameraMotionCache = ICameraTransitionFromCurrent.Create(Instance.CameraMotion);
			return _CameraMotionCache;
		}
	}

	public virtual List<IActorLookAt>? ActorLookAtArray
	{
		get
		{
			if (_ActorLookAtArrayInited)
			{
				return _ActorLookAtArrayCache;
			}
			_ActorLookAtArrayInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int actorLookAtArrayLength = Instance.ActorLookAtArrayLength;
			_ActorLookAtArrayCache = new List<IActorLookAt>(actorLookAtArrayLength);
			for (int i = 0; i < actorLookAtArrayLength; i++)
			{
				_ActorLookAtArrayCache.Add(IActorLookAt.Create(Instance.ActorLookAtArray(i)));
			}
			return _ActorLookAtArrayCache;
		}
	}

	public static ITalkOptionFocusPerformance Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionFocusPerformance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionFocusPerformance
		{
			Instance = instance.Value
		};
	}
}
