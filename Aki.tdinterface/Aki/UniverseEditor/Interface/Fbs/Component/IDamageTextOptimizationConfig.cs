using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDamageTextOptimizationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformanceOptimizationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformanceOptimizationType.PlaneMovementOptimization;
			}
			return (EPerformanceOptimizationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool UseRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IDamageTextOptimizationConfig GetRootAsIDamageTextOptimizationConfig(ByteBuffer _bb)
	{
		return GetRootAsIDamageTextOptimizationConfig(_bb, default);
	}

	public static IDamageTextOptimizationConfig GetRootAsIDamageTextOptimizationConfig(ByteBuffer _bb, IDamageTextOptimizationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDamageTextOptimizationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDamageTextOptimizationConfig> CreateIDamageTextOptimizationConfig(FlatBufferBuilder builder, EPerformanceOptimizationType Type = EPerformanceOptimizationType.PlaneMovementOptimization, bool UseRange = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddUseRange(builder, UseRange);
		AddType(builder, Type);
		return EndIDamageTextOptimizationConfig(builder);
	}

	public static void StartIDamageTextOptimizationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformanceOptimizationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUseRange(FlatBufferBuilder builder, bool useRange)
	{
		builder.AddBool(1, useRange, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDamageTextOptimizationConfig> EndIDamageTextOptimizationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDamageTextOptimizationConfig>(builder.EndTable());
	}

	public IDamageTextOptimizationConfigT UnPack()
	{
		IDamageTextOptimizationConfigT damageTextOptimizationConfigT = new IDamageTextOptimizationConfigT();
		UnPackTo(damageTextOptimizationConfigT);
		return damageTextOptimizationConfigT;
	}

	public void UnPackTo(IDamageTextOptimizationConfigT _o)
	{
		_o.Type = Type;
		_o.UseRange = UseRange;
		_o.NullMask = NullMask;
	}

	public static Offset<IDamageTextOptimizationConfig> Pack(FlatBufferBuilder builder, IDamageTextOptimizationConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDamageTextOptimizationConfig(builder, _o.Type, _o.UseRange, _o.NullMask);
	}
}
