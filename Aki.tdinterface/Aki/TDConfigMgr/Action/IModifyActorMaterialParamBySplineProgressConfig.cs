using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyActorMaterialParamBySplineProgressConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IModifyActorMaterialParamBySplineProgressConfig? FbInstance;

	protected IModifyActorMaterialParamBySplineProgressConfig_SetValue? PocoInterface;

	public virtual EModifyActorMaterialParamBySplineProgressType Type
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

	public virtual IModifyActorMaterialParamBySplineProgressTarget? MoveTarget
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

	public virtual int SplineEntityId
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

	private IModifyActorMaterialParamBySplineProgressConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IModifyActorMaterialParamBySplineProgressConfig_SetValue());
	}

	public static IModifyActorMaterialParamBySplineProgressConfig Create(Aki.TDConfigMgr.Action.Fb.IModifyActorMaterialParamBySplineProgressConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressConfig
		{
			FbInstance = instance
		};
	}

	public static IModifyActorMaterialParamBySplineProgressConfig CreateFromSetValue(IModifyActorMaterialParamBySplineProgressConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressConfig
		{
			PocoInterface = value
		};
	}

	public IModifyActorMaterialParamBySplineProgressConfig_SetValue ToSetValue()
	{
		return new IModifyActorMaterialParamBySplineProgressConfig_SetValue
		{
			Type = Type,
			MoveTarget = MoveTarget,
			SplineEntityId = SplineEntityId
		};
	}
}
