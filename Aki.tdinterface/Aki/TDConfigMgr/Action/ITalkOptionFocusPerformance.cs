using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionFocusPerformance
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkOptionFocusPerformance? FbInstance;

	protected ITalkOptionFocusPerformance_SetValue? PocoInterface;

	private ICameraTransitionFromCurrent _CameraMotionCache;

	private bool _CameraMotionInited;

	private List<IActorLookAt>? _ActorLookAtArrayCache;

	private bool _ActorLookAtArrayInited;

	public virtual float CooldownTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CooldownTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.CooldownTime;
		}
		set
		{
			GetOrCreatePoco().CooldownTime = value;
		}
	}

	public virtual ICameraTransitionFromCurrent? CameraMotion
	{
		get
		{
			if (_CameraMotionInited)
			{
				return _CameraMotionCache;
			}
			_CameraMotionInited = true;
			if (FbInstance != null)
			{
				_CameraMotionCache = ICameraTransitionFromCurrent.Create(FbInstance.CameraMotion);
			}
			else
			{
				_CameraMotionCache = PocoInterface?.CameraMotion;
			}
			return _CameraMotionCache;
		}
		set
		{
			GetOrCreatePoco().CameraMotion = value;
			_CameraMotionInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorLookAt> actorLookAtArray = FbInstance.ActorLookAtArray;
				if (actorLookAtArray != null)
				{
					_ActorLookAtArrayCache = new List<IActorLookAt>(actorLookAtArray.Count);
					for (int i = 0; i < actorLookAtArray.Count; i++)
					{
						_ActorLookAtArrayCache.Add(IActorLookAt.Create(actorLookAtArray[i]));
					}
				}
			}
			else
			{
				_ActorLookAtArrayCache = PocoInterface?.ActorLookAtArray;
			}
			return _ActorLookAtArrayCache;
		}
		set
		{
			GetOrCreatePoco().ActorLookAtArray = value;
			_ActorLookAtArrayInited = false;
		}
	}

	private ITalkOptionFocusPerformance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionFocusPerformance_SetValue());
	}

	public static ITalkOptionFocusPerformance Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionFocusPerformance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionFocusPerformance
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionFocusPerformance CreateFromSetValue(ITalkOptionFocusPerformance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionFocusPerformance
		{
			PocoInterface = value
		};
	}

	public ITalkOptionFocusPerformance_SetValue ToSetValue()
	{
		return new ITalkOptionFocusPerformance_SetValue
		{
			CooldownTime = CooldownTime,
			CameraMotion = CameraMotion,
			ActorLookAtArray = ActorLookAtArray
		};
	}
}
