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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<ISplineComponent> CreateISplineComponent(FlatBufferBuilder builder, bool Disabled = false, TSplineOption Option_type = TSplineOption.NONE, int OptionOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddOption(builder, OptionOffset);
		AddNullMask(builder, NullMask);
		AddOptionType(builder, Option_type);
		AddDisabled(builder, Disabled);
		return EndISplineComponent(builder);
	}

	public static void StartISplineComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TSplineOption optionType)
	{
		builder.AddByte(1, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(2, optionOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISplineComponent> EndISplineComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineComponent>(builder.EndTable());
	}

	public ISplineComponentT UnPack()
	{
		ISplineComponentT splineComponentT = new ISplineComponentT();
		UnPackTo(splineComponentT);
		return splineComponentT;
	}

	public void UnPackTo(ISplineComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Option = new TSplineOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TSplineOption.IAirPassageSpline:
			_o.Option.Value = (this.Option<IAirPassageSpline>().HasValue ? this.Option<IAirPassageSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IButterflySpline:
			_o.Option.Value = (this.Option<IButterflySpline>().HasValue ? this.Option<IButterflySpline>().Value.UnPack() : null);
			break;
		case TSplineOption.ICommonSpline:
			_o.Option.Value = (this.Option<ICommonSpline>().HasValue ? this.Option<ICommonSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IContinuesVariableSpeedMovementSpline:
			_o.Option.Value = (this.Option<IContinuesVariableSpeedMovementSpline>().HasValue ? this.Option<IContinuesVariableSpeedMovementSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IEffectSpline:
			_o.Option.Value = (this.Option<IEffectSpline>().HasValue ? this.Option<IEffectSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.ILevelAISpline:
			_o.Option.Value = (this.Option<ILevelAISpline>().HasValue ? this.Option<ILevelAISpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IMotorSlideSpline:
			_o.Option.Value = (this.Option<IMotorSlideSpline>().HasValue ? this.Option<IMotorSlideSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IParkourSpline:
			_o.Option.Value = (this.Option<IParkourSpline>().HasValue ? this.Option<IParkourSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IPatrolSpline:
			_o.Option.Value = (this.Option<IPatrolSpline>().HasValue ? this.Option<IPatrolSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IRangeSpline:
			_o.Option.Value = (this.Option<IRangeSpline>().HasValue ? this.Option<IRangeSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.ISwordRiderRailSpline:
			_o.Option.Value = (this.Option<ISwordRiderRailSpline>().HasValue ? this.Option<ISwordRiderRailSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.ITimePatrolSpline:
			_o.Option.Value = (this.Option<ITimePatrolSpline>().HasValue ? this.Option<ITimePatrolSpline>().Value.UnPack() : null);
			break;
		case TSplineOption.IWaySpline:
			_o.Option.Value = (this.Option<IWaySpline>().HasValue ? this.Option<IWaySpline>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISplineComponent> Pack(FlatBufferBuilder builder, ISplineComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSplineOption option_type = ((_o.Option != null) ? _o.Option.Type : TSplineOption.NONE);
		int optionOffset = ((_o.Option != null) ? TSplineOptionUnion.Pack(builder, _o.Option) : 0);
		return CreateISplineComponent(builder, _o.Disabled, option_type, optionOffset, _o.NullMask);
	}
}
