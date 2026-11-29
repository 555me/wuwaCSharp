using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISplineType_UnionUnion
{
	public ISplineType_Union Type { get; set; }

	public object Value { get; set; }

	public ISplineType_UnionUnion()
	{
		Type = ISplineType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISplineTypeT AsISplineType()
	{
		return As<ISplineTypeT>();
	}

	public static ISplineType_UnionUnion FromISplineType(ISplineTypeT _isplinetype)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.ISplineType,
			Value = _isplinetype
		};
	}

	public ICommonSplineT AsICommonSpline()
	{
		return As<ICommonSplineT>();
	}

	public static ISplineType_UnionUnion FromICommonSpline(ICommonSplineT _icommonspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.ICommonSpline,
			Value = _icommonspline
		};
	}

	public IParkourSplineT AsIParkourSpline()
	{
		return As<IParkourSplineT>();
	}

	public static ISplineType_UnionUnion FromIParkourSpline(IParkourSplineT _iparkourspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IParkourSpline,
			Value = _iparkourspline
		};
	}

	public IButterflySplineT AsIButterflySpline()
	{
		return As<IButterflySplineT>();
	}

	public static ISplineType_UnionUnion FromIButterflySpline(IButterflySplineT _ibutterflyspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IButterflySpline,
			Value = _ibutterflyspline
		};
	}

	public IEffectSplineT AsIEffectSpline()
	{
		return As<IEffectSplineT>();
	}

	public static ISplineType_UnionUnion FromIEffectSpline(IEffectSplineT _ieffectspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IEffectSpline,
			Value = _ieffectspline
		};
	}

	public IPatrolSplineT AsIPatrolSpline()
	{
		return As<IPatrolSplineT>();
	}

	public static ISplineType_UnionUnion FromIPatrolSpline(IPatrolSplineT _ipatrolspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IPatrolSpline,
			Value = _ipatrolspline
		};
	}

	public ILevelAISplineT AsILevelAISpline()
	{
		return As<ILevelAISplineT>();
	}

	public static ISplineType_UnionUnion FromILevelAISpline(ILevelAISplineT _ilevelaispline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.ILevelAISpline,
			Value = _ilevelaispline
		};
	}

	public IAirPassageSplineT AsIAirPassageSpline()
	{
		return As<IAirPassageSplineT>();
	}

	public static ISplineType_UnionUnion FromIAirPassageSpline(IAirPassageSplineT _iairpassagespline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IAirPassageSpline,
			Value = _iairpassagespline
		};
	}

	public IContinuesVariableSpeedMovementSplineT AsIContinuesVariableSpeedMovementSpline()
	{
		return As<IContinuesVariableSpeedMovementSplineT>();
	}

	public static ISplineType_UnionUnion FromIContinuesVariableSpeedMovementSpline(IContinuesVariableSpeedMovementSplineT _icontinuesvariablespeedmovementspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IContinuesVariableSpeedMovementSpline,
			Value = _icontinuesvariablespeedmovementspline
		};
	}

	public ITimePatrolSplineT AsITimePatrolSpline()
	{
		return As<ITimePatrolSplineT>();
	}

	public static ISplineType_UnionUnion FromITimePatrolSpline(ITimePatrolSplineT _itimepatrolspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.ITimePatrolSpline,
			Value = _itimepatrolspline
		};
	}

	public IRangeSplineT AsIRangeSpline()
	{
		return As<IRangeSplineT>();
	}

	public static ISplineType_UnionUnion FromIRangeSpline(IRangeSplineT _irangespline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IRangeSpline,
			Value = _irangespline
		};
	}

	public IWaySplineT AsIWaySpline()
	{
		return As<IWaySplineT>();
	}

	public static ISplineType_UnionUnion FromIWaySpline(IWaySplineT _iwayspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IWaySpline,
			Value = _iwayspline
		};
	}

	public IMotorSlideSplineT AsIMotorSlideSpline()
	{
		return As<IMotorSlideSplineT>();
	}

	public static ISplineType_UnionUnion FromIMotorSlideSpline(IMotorSlideSplineT _imotorslidespline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.IMotorSlideSpline,
			Value = _imotorslidespline
		};
	}

	public ISwordRiderRailSplineT AsISwordRiderRailSpline()
	{
		return As<ISwordRiderRailSplineT>();
	}

	public static ISplineType_UnionUnion FromISwordRiderRailSpline(ISwordRiderRailSplineT _iswordriderrailspline)
	{
		return new ISplineType_UnionUnion
		{
			Type = ISplineType_Union.ISwordRiderRailSpline,
			Value = _iswordriderrailspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISplineType_UnionUnion _o)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISplineType_Union.ISplineType => ISplineType.Pack(builder, _o.AsISplineType()).Value, 
			ISplineType_Union.ICommonSpline => ICommonSpline.Pack(builder, _o.AsICommonSpline()).Value, 
			ISplineType_Union.IParkourSpline => IParkourSpline.Pack(builder, _o.AsIParkourSpline()).Value, 
			ISplineType_Union.IButterflySpline => IButterflySpline.Pack(builder, _o.AsIButterflySpline()).Value, 
			ISplineType_Union.IEffectSpline => IEffectSpline.Pack(builder, _o.AsIEffectSpline()).Value, 
			ISplineType_Union.IPatrolSpline => IPatrolSpline.Pack(builder, _o.AsIPatrolSpline()).Value, 
			ISplineType_Union.ILevelAISpline => ILevelAISpline.Pack(builder, _o.AsILevelAISpline()).Value, 
			ISplineType_Union.IAirPassageSpline => IAirPassageSpline.Pack(builder, _o.AsIAirPassageSpline()).Value, 
			ISplineType_Union.IContinuesVariableSpeedMovementSpline => IContinuesVariableSpeedMovementSpline.Pack(builder, _o.AsIContinuesVariableSpeedMovementSpline()).Value, 
			ISplineType_Union.ITimePatrolSpline => ITimePatrolSpline.Pack(builder, _o.AsITimePatrolSpline()).Value, 
			ISplineType_Union.IRangeSpline => IRangeSpline.Pack(builder, _o.AsIRangeSpline()).Value, 
			ISplineType_Union.IWaySpline => IWaySpline.Pack(builder, _o.AsIWaySpline()).Value, 
			ISplineType_Union.IMotorSlideSpline => IMotorSlideSpline.Pack(builder, _o.AsIMotorSlideSpline()).Value, 
			ISplineType_Union.ISwordRiderRailSpline => ISwordRiderRailSpline.Pack(builder, _o.AsISwordRiderRailSpline()).Value, 
			_ => 0, 
		};
	}
}
