using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISplineComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TSplineOption OptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSplineOption.NONE;
			}
			return (TSplineOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISplineComponent GetRootAsISplineComponent(ByteBuffer _bb)
	{
		return GetRootAsISplineComponent(_bb, default);
	}

	public static ISplineComponent GetRootAsISplineComponent(ByteBuffer _bb, ISplineComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAirPassageSpline OptionAsIAirPassageSpline()
	{
		return this.Option<IAirPassageSpline>().Value;
	}

	public IButterflySpline OptionAsIButterflySpline()
	{
		return this.Option<IButterflySpline>().Value;
	}

	public ICommonSpline OptionAsICommonSpline()
	{
		return this.Option<ICommonSpline>().Value;
	}

	public IContinuesVariableSpeedMovementSpline OptionAsIContinuesVariableSpeedMovementSpline()
	{
		return this.Option<IContinuesVariableSpeedMovementSpline>().Value;
	}

	public IDynamicCameraSpline OptionAsIDynamicCameraSpline()
	{
		return this.Option<IDynamicCameraSpline>().Value;
	}

	public IEffectSpline OptionAsIEffectSpline()
	{
		return this.Option<IEffectSpline>().Value;
	}

	public ILevelAISpline OptionAsILevelAISpline()
	{
		return this.Option<ILevelAISpline>().Value;
	}

	public IMotorSlideSpline OptionAsIMotorSlideSpline()
	{
		return this.Option<IMotorSlideSpline>().Value;
	}

	public IParkourSpline OptionAsIParkourSpline()
	{
		return this.Option<IParkourSpline>().Value;
	}

	public IPatrolSpline OptionAsIPatrolSpline()
	{
		return this.Option<IPatrolSpline>().Value;
	}

	public IRangeSpline OptionAsIRangeSpline()
	{
		return this.Option<IRangeSpline>().Value;
	}

	public ISwordRiderRailSpline OptionAsISwordRiderRailSpline()
	{
		return this.Option<ISwordRiderRailSpline>().Value;
	}

	public ITimePatrolSpline OptionAsITimePatrolSpline()
	{
		return this.Option<ITimePatrolSpline>().Value;
	}

	public IWaySpline OptionAsIWaySpline()
	{
		return this.Option<IWaySpline>().Value;
	}
}
