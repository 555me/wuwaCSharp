using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TSplineOptionUnion
{
	public TSplineOption Type { get; set; }

	public object Value { get; set; }

	public TSplineOptionUnion()
	{
		Type = TSplineOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAirPassageSplineT AsIAirPassageSpline()
	{
		return As<IAirPassageSplineT>();
	}

	public static TSplineOptionUnion FromIAirPassageSpline(IAirPassageSplineT _iairpassagespline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IAirPassageSpline,
			Value = _iairpassagespline
		};
	}

	public IButterflySplineT AsIButterflySpline()
	{
		return As<IButterflySplineT>();
	}

	public static TSplineOptionUnion FromIButterflySpline(IButterflySplineT _ibutterflyspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IButterflySpline,
			Value = _ibutterflyspline
		};
	}

	public ICommonSplineT AsICommonSpline()
	{
		return As<ICommonSplineT>();
	}

	public static TSplineOptionUnion FromICommonSpline(ICommonSplineT _icommonspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.ICommonSpline,
			Value = _icommonspline
		};
	}

	public IContinuesVariableSpeedMovementSplineT AsIContinuesVariableSpeedMovementSpline()
	{
		return As<IContinuesVariableSpeedMovementSplineT>();
	}

	public static TSplineOptionUnion FromIContinuesVariableSpeedMovementSpline(IContinuesVariableSpeedMovementSplineT _icontinuesvariablespeedmovementspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IContinuesVariableSpeedMovementSpline,
			Value = _icontinuesvariablespeedmovementspline
		};
	}

	public IEffectSplineT AsIEffectSpline()
	{
		return As<IEffectSplineT>();
	}

	public static TSplineOptionUnion FromIEffectSpline(IEffectSplineT _ieffectspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IEffectSpline,
			Value = _ieffectspline
		};
	}

	public ILevelAISplineT AsILevelAISpline()
	{
		return As<ILevelAISplineT>();
	}

	public static TSplineOptionUnion FromILevelAISpline(ILevelAISplineT _ilevelaispline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.ILevelAISpline,
			Value = _ilevelaispline
		};
	}

	public IMotorSlideSplineT AsIMotorSlideSpline()
	{
		return As<IMotorSlideSplineT>();
	}

	public static TSplineOptionUnion FromIMotorSlideSpline(IMotorSlideSplineT _imotorslidespline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IMotorSlideSpline,
			Value = _imotorslidespline
		};
	}

	public IParkourSplineT AsIParkourSpline()
	{
		return As<IParkourSplineT>();
	}

	public static TSplineOptionUnion FromIParkourSpline(IParkourSplineT _iparkourspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IParkourSpline,
			Value = _iparkourspline
		};
	}

	public IPatrolSplineT AsIPatrolSpline()
	{
		return As<IPatrolSplineT>();
	}

	public static TSplineOptionUnion FromIPatrolSpline(IPatrolSplineT _ipatrolspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IPatrolSpline,
			Value = _ipatrolspline
		};
	}

	public IRangeSplineT AsIRangeSpline()
	{
		return As<IRangeSplineT>();
	}

	public static TSplineOptionUnion FromIRangeSpline(IRangeSplineT _irangespline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IRangeSpline,
			Value = _irangespline
		};
	}

	public ISwordRiderRailSplineT AsISwordRiderRailSpline()
	{
		return As<ISwordRiderRailSplineT>();
	}

	public static TSplineOptionUnion FromISwordRiderRailSpline(ISwordRiderRailSplineT _iswordriderrailspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.ISwordRiderRailSpline,
			Value = _iswordriderrailspline
		};
	}

	public ITimePatrolSplineT AsITimePatrolSpline()
	{
		return As<ITimePatrolSplineT>();
	}

	public static TSplineOptionUnion FromITimePatrolSpline(ITimePatrolSplineT _itimepatrolspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.ITimePatrolSpline,
			Value = _itimepatrolspline
		};
	}

	public IWaySplineT AsIWaySpline()
	{
		return As<IWaySplineT>();
	}

	public static TSplineOptionUnion FromIWaySpline(IWaySplineT _iwayspline)
	{
		return new TSplineOptionUnion
		{
			Type = TSplineOption.IWaySpline,
			Value = _iwayspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSplineOptionUnion _o)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSplineOption.IAirPassageSpline => IAirPassageSpline.Pack(builder, _o.AsIAirPassageSpline()).Value, 
			TSplineOption.IButterflySpline => IButterflySpline.Pack(builder, _o.AsIButterflySpline()).Value, 
			TSplineOption.ICommonSpline => ICommonSpline.Pack(builder, _o.AsICommonSpline()).Value, 
			TSplineOption.IContinuesVariableSpeedMovementSpline => IContinuesVariableSpeedMovementSpline.Pack(builder, _o.AsIContinuesVariableSpeedMovementSpline()).Value, 
			TSplineOption.IEffectSpline => IEffectSpline.Pack(builder, _o.AsIEffectSpline()).Value, 
			TSplineOption.ILevelAISpline => ILevelAISpline.Pack(builder, _o.AsILevelAISpline()).Value, 
			TSplineOption.IMotorSlideSpline => IMotorSlideSpline.Pack(builder, _o.AsIMotorSlideSpline()).Value, 
			TSplineOption.IParkourSpline => IParkourSpline.Pack(builder, _o.AsIParkourSpline()).Value, 
			TSplineOption.IPatrolSpline => IPatrolSpline.Pack(builder, _o.AsIPatrolSpline()).Value, 
			TSplineOption.IRangeSpline => IRangeSpline.Pack(builder, _o.AsIRangeSpline()).Value, 
			TSplineOption.ISwordRiderRailSpline => ISwordRiderRailSpline.Pack(builder, _o.AsISwordRiderRailSpline()).Value, 
			TSplineOption.ITimePatrolSpline => ITimePatrolSpline.Pack(builder, _o.AsITimePatrolSpline()).Value, 
			TSplineOption.IWaySpline => IWaySpline.Pack(builder, _o.AsIWaySpline()).Value, 
			_ => 0, 
		};
	}
}
