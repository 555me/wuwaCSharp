using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class BeginFlowTemplate : ActionParams
{
	private IBeginFlowTemplate Instance;

	private List<IFlowActorUnit> _ActorsCache;

	private bool _ActorsInited;

	private List<int>? _MontageIdsCache;

	private bool _MontageIdsInited;

	private IFaceShadowRangeLock? _FaceShadowRangeLockCache;

	private bool _FaceShadowRangeLockInited;

	public virtual bool? _Folded
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance._Folded;
		}
	}

	public virtual List<IFlowActorUnit> Actors
	{
		get
		{
			if (_ActorsInited)
			{
				return _ActorsCache;
			}
			_ActorsInited = true;
			int actorsLength = Instance.ActorsLength;
			_ActorsCache = new List<IFlowActorUnit>(actorsLength);
			for (int i = 0; i < actorsLength; i++)
			{
				_ActorsCache.Add(IFlowActorUnit.Create(Instance.Actors(i)));
			}
			return _ActorsCache;
		}
	}

	public virtual List<int>? MontageIds
	{
		get
		{
			if (_MontageIdsInited)
			{
				return _MontageIdsCache;
			}
			_MontageIdsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int montageIdsLength = Instance.MontageIdsLength;
			_MontageIdsCache = new List<int>(montageIdsLength);
			for (int i = 0; i < montageIdsLength; i++)
			{
				_MontageIdsCache.Add(Instance.MontageIds(i));
			}
			return _MontageIdsCache;
		}
	}

	public virtual bool? UseFreeCamera
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.UseFreeCamera;
		}
	}

	public virtual IFaceShadowRangeLock? FaceShadowRangeLock
	{
		get
		{
			if (_FaceShadowRangeLockInited)
			{
				return _FaceShadowRangeLockCache;
			}
			_FaceShadowRangeLockInited = true;
			_FaceShadowRangeLockCache = IFaceShadowRangeLock.Create(Instance.FaceShadowRangeLock);
			return _FaceShadowRangeLockCache;
		}
	}

	public virtual bool? IsSwitchMainRole
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsSwitchMainRole;
		}
	}

	public virtual bool? IsUseSeqFace
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.IsUseSeqFace;
		}
	}

	public static BeginFlowTemplate Create(IBeginFlowTemplate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BeginFlowTemplate
		{
			Instance = instance.Value
		};
	}
}
