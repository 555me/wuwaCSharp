using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyActorMaterialParamBySplineProgressEnterSpline : IModifyActorMaterialParamBySplineProgressConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IModifyActorMaterialParamBySplineProgressEnterSpline? FbInstance;

	protected new IModifyActorMaterialParamBySplineProgressEnterSpline_SetValue? PocoInterface;

	private List<IActorRefWithMaterialParam> _ActorRefsCache;

	private bool _ActorRefsInited;

	public override EModifyActorMaterialParamBySplineProgressType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModifyActorMaterialParamBySplineProgressType.EnterSpline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override IModifyActorMaterialParamBySplineProgressTarget? MoveTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveTarget;
			}
			return PocoInterface?.MoveTarget;
		}
		set
		{
			GetOrCreatePoco().MoveTarget = value;
		}
	}

	public override int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual List<IActorRefWithMaterialParam> ActorRefs
	{
		get
		{
			if (_ActorRefsInited)
			{
				return _ActorRefsCache;
			}
			_ActorRefsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IActorRefWithMaterialParam> actorRefs = FbInstance.ActorRefs;
				if (actorRefs != null)
				{
					_ActorRefsCache = new List<IActorRefWithMaterialParam>(actorRefs.Count);
					for (int i = 0; i < actorRefs.Count; i++)
					{
						_ActorRefsCache.Add(IActorRefWithMaterialParam.Create(actorRefs[i]));
					}
				}
			}
			else
			{
				_ActorRefsCache = PocoInterface?.ActorRefs;
			}
			return _ActorRefsCache;
		}
		set
		{
			GetOrCreatePoco().ActorRefs = value;
			_ActorRefsInited = false;
		}
	}

	private IModifyActorMaterialParamBySplineProgressEnterSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifyActorMaterialParamBySplineProgressEnterSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifyActorMaterialParamBySplineProgressEnterSpline_SetValue());
	}

	public static IModifyActorMaterialParamBySplineProgressEnterSpline Create(Aki.TDConfigMgr.Action.Fb.IModifyActorMaterialParamBySplineProgressEnterSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressEnterSpline
		{
			FbInstance = instance
		};
	}

	public static IModifyActorMaterialParamBySplineProgressEnterSpline CreateFromSetValue(IModifyActorMaterialParamBySplineProgressEnterSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressEnterSpline
		{
			PocoInterface = value
		};
	}

	public new IModifyActorMaterialParamBySplineProgressEnterSpline_SetValue ToSetValue()
	{
		return new IModifyActorMaterialParamBySplineProgressEnterSpline_SetValue
		{
			Type = Type,
			MoveTarget = MoveTarget,
			SplineEntityId = SplineEntityId,
			ActorRefs = ActorRefs
		};
	}
}
