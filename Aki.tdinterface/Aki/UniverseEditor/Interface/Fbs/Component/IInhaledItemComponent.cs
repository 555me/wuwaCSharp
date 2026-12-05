using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhaledItemComponent : IFlatbufferObject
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

	public int InhaledStrength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InhaledInterruptionRecoveryTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IInhaledPerformance? InhaledPerformance
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IInhaledPerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInhaledPerResultType InhaledPerResultType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TInhaledPerResultType.NONE;
			}
			return (TInhaledPerResultType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IInhaledItemComponent GetRootAsIInhaledItemComponent(ByteBuffer _bb)
	{
		return GetRootAsIInhaledItemComponent(_bb, default);
	}

	public static IInhaledItemComponent GetRootAsIInhaledItemComponent(ByteBuffer _bb, IInhaledItemComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhaledItemComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InhaledPerResult<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInhaledChangeSelfState InhaledPerResultAsIInhaledChangeSelfState()
	{
		return this.InhaledPerResult<IInhaledChangeSelfState>().Value;
	}

	public IInhaledDestroySelf InhaledPerResultAsIInhaledDestroySelf()
	{
		return this.InhaledPerResult<IInhaledDestroySelf>().Value;
	}

	public static Offset<IInhaledItemComponent> CreateIInhaledItemComponent(FlatBufferBuilder builder, bool Disabled = false, int InhaledStrength = 0, int InhaledInterruptionRecoveryTime = 0, Offset<IInhaledPerformance> InhaledPerformanceOffset = default(Offset<IInhaledPerformance>), TInhaledPerResultType InhaledPerResult_type = TInhaledPerResultType.NONE, int InhaledPerResultOffset = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddInhaledPerResult(builder, InhaledPerResultOffset);
		AddInhaledPerformance(builder, InhaledPerformanceOffset);
		AddInhaledInterruptionRecoveryTime(builder, InhaledInterruptionRecoveryTime);
		AddInhaledStrength(builder, InhaledStrength);
		AddNullMask(builder, NullMask);
		AddInhaledPerResultType(builder, InhaledPerResult_type);
		AddDisabled(builder, Disabled);
		return EndIInhaledItemComponent(builder);
	}

	public static void StartIInhaledItemComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddInhaledStrength(FlatBufferBuilder builder, int inhaledStrength)
	{
		builder.AddInt(1, inhaledStrength, 0);
	}

	public static void AddInhaledInterruptionRecoveryTime(FlatBufferBuilder builder, int inhaledInterruptionRecoveryTime)
	{
		builder.AddInt(2, inhaledInterruptionRecoveryTime, 0);
	}

	public static void AddInhaledPerformance(FlatBufferBuilder builder, Offset<IInhaledPerformance> inhaledPerformanceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, inhaledPerformanceOffset.Value, 0);
	}

	public static void AddInhaledPerResultType(FlatBufferBuilder builder, TInhaledPerResultType inhaledPerResultType)
	{
		builder.AddByte(4, (byte)inhaledPerResultType, (byte)0);
	}

	public static void AddInhaledPerResult(FlatBufferBuilder builder, int inhaledPerResultOffset)
	{
		builder.AddOffset(5, inhaledPerResultOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IInhaledItemComponent> EndIInhaledItemComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInhaledItemComponent>(builder.EndTable());
	}

	public IInhaledItemComponentT UnPack()
	{
		IInhaledItemComponentT inhaledItemComponentT = new IInhaledItemComponentT();
		UnPackTo(inhaledItemComponentT);
		return inhaledItemComponentT;
	}

	public void UnPackTo(IInhaledItemComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.InhaledStrength = InhaledStrength;
		_o.InhaledInterruptionRecoveryTime = InhaledInterruptionRecoveryTime;
		_o.InhaledPerformance = (InhaledPerformance.HasValue ? InhaledPerformance.Value.UnPack() : null);
		_o.InhaledPerResult = new TInhaledPerResultTypeUnion();
		_o.InhaledPerResult.Type = InhaledPerResultType;
		switch (InhaledPerResultType)
		{
		case TInhaledPerResultType.IInhaledChangeSelfState:
			_o.InhaledPerResult.Value = (this.InhaledPerResult<IInhaledChangeSelfState>().HasValue ? this.InhaledPerResult<IInhaledChangeSelfState>().Value.UnPack() : null);
			break;
		case TInhaledPerResultType.IInhaledDestroySelf:
			_o.InhaledPerResult.Value = (this.InhaledPerResult<IInhaledDestroySelf>().HasValue ? this.InhaledPerResult<IInhaledDestroySelf>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IInhaledItemComponent> Pack(FlatBufferBuilder builder, IInhaledItemComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IInhaledPerformance> inhaledPerformanceOffset = ((_o.InhaledPerformance == null) ? default(Offset<IInhaledPerformance>) : IInhaledPerformance.Pack(builder, _o.InhaledPerformance));
		TInhaledPerResultType inhaledPerResult_type = ((_o.InhaledPerResult != null) ? _o.InhaledPerResult.Type : TInhaledPerResultType.NONE);
		int inhaledPerResultOffset = ((_o.InhaledPerResult != null) ? TInhaledPerResultTypeUnion.Pack(builder, _o.InhaledPerResult) : 0);
		return CreateIInhaledItemComponent(builder, _o.Disabled, _o.InhaledStrength, _o.InhaledInterruptionRecoveryTime, inhaledPerformanceOffset, inhaledPerResult_type, inhaledPerResultOffset, _o.NullMask);
	}
}
