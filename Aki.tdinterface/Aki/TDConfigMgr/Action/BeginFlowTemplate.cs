using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class BeginFlowTemplate : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.BeginFlowTemplate? FbInstance;

	protected BeginFlowTemplate_SetValue? PocoInterface;

	private List<IFlowActorUnit> _ActorsCache;

	private bool _ActorsInited;

	private IFaceShadowRangeLock _FaceShadowRangeLockCache;

	private bool _FaceShadowRangeLockInited;

	public virtual bool? _Folded
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._Folded;
			}
			return PocoInterface?._Folded;
		}
		set
		{
			GetOrCreatePoco()._Folded = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IFlowActorUnit> actors = FbInstance.Actors;
				if (actors != null)
				{
					_ActorsCache = new List<IFlowActorUnit>(actors.Count);
					for (int i = 0; i < actors.Count; i++)
					{
						_ActorsCache.Add(IFlowActorUnit.Create(actors[i]));
					}
				}
			}
			else
			{
				_ActorsCache = PocoInterface?.Actors;
			}
			return _ActorsCache;
		}
		set
		{
			GetOrCreatePoco().Actors = value;
			_ActorsInited = false;
		}
	}

	public virtual List<int>? MontageIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageIds;
			}
			return PocoInterface?.MontageIds;
		}
		set
		{
			GetOrCreatePoco().MontageIds = value;
		}
	}

	public virtual bool? UseFreeCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseFreeCamera;
			}
			return PocoInterface?.UseFreeCamera;
		}
		set
		{
			GetOrCreatePoco().UseFreeCamera = value;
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
			if (FbInstance != null)
			{
				_FaceShadowRangeLockCache = IFaceShadowRangeLock.Create(FbInstance.FaceShadowRangeLock);
			}
			else
			{
				_FaceShadowRangeLockCache = PocoInterface?.FaceShadowRangeLock;
			}
			return _FaceShadowRangeLockCache;
		}
		set
		{
			GetOrCreatePoco().FaceShadowRangeLock = value;
			_FaceShadowRangeLockInited = false;
		}
	}

	public virtual bool? IsSwitchMainRole
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSwitchMainRole;
			}
			return PocoInterface?.IsSwitchMainRole;
		}
		set
		{
			GetOrCreatePoco().IsSwitchMainRole = value;
		}
	}

	public virtual bool? IsUseSeqFace
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsUseSeqFace;
			}
			return PocoInterface?.IsUseSeqFace;
		}
		set
		{
			GetOrCreatePoco().IsUseSeqFace = value;
		}
	}

	private BeginFlowTemplate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new BeginFlowTemplate_SetValue());
	}

	public static BeginFlowTemplate Create(Aki.TDConfigMgr.Action.Fb.BeginFlowTemplate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BeginFlowTemplate
		{
			FbInstance = instance
		};
	}

	public static BeginFlowTemplate CreateFromSetValue(BeginFlowTemplate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BeginFlowTemplate
		{
			PocoInterface = value
		};
	}

	public BeginFlowTemplate_SetValue ToSetValue()
	{
		return new BeginFlowTemplate_SetValue
		{
			_Folded = _Folded,
			Actors = Actors,
			MontageIds = MontageIds,
			UseFreeCamera = UseFreeCamera,
			FaceShadowRangeLock = FaceShadowRangeLock,
			IsSwitchMainRole = IsSwitchMainRole,
			IsUseSeqFace = IsUseSeqFace
		};
	}
}
