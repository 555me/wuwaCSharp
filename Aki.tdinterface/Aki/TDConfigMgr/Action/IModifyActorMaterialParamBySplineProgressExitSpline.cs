using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyActorMaterialParamBySplineProgressExitSpline : IModifyActorMaterialParamBySplineProgressConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IModifyActorMaterialParamBySplineProgressExitSpline? FbInstance;

	protected new IModifyActorMaterialParamBySplineProgressExitSpline_SetValue? PocoInterface;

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

	private IModifyActorMaterialParamBySplineProgressExitSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifyActorMaterialParamBySplineProgressExitSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifyActorMaterialParamBySplineProgressExitSpline_SetValue());
	}

	public static IModifyActorMaterialParamBySplineProgressExitSpline Create(Aki.TDConfigMgr.Action.Fb.IModifyActorMaterialParamBySplineProgressExitSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressExitSpline
		{
			FbInstance = instance
		};
	}

	public static IModifyActorMaterialParamBySplineProgressExitSpline CreateFromSetValue(IModifyActorMaterialParamBySplineProgressExitSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyActorMaterialParamBySplineProgressExitSpline
		{
			PocoInterface = value
		};
	}

	public new IModifyActorMaterialParamBySplineProgressExitSpline_SetValue ToSetValue()
	{
		return new IModifyActorMaterialParamBySplineProgressExitSpline_SetValue
		{
			Type = Type,
			MoveTarget = MoveTarget,
			SplineEntityId = SplineEntityId
		};
	}
}
