using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitTimeScaleRatio : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float TimeRatio
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxExtraTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ValueRatio
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IHitTimeScaleRatio GetRootAsIHitTimeScaleRatio(ByteBuffer _bb)
	{
		return GetRootAsIHitTimeScaleRatio(_bb, default);
	}

	public static IHitTimeScaleRatio GetRootAsIHitTimeScaleRatio(ByteBuffer _bb, IHitTimeScaleRatio obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitTimeScaleRatio __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitTimeScaleRatio> CreateIHitTimeScaleRatio(FlatBufferBuilder builder, float TimeRatio = 0f, float MaxExtraTime = 0f, float ValueRatio = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddValueRatio(builder, ValueRatio);
		AddMaxExtraTime(builder, MaxExtraTime);
		AddTimeRatio(builder, TimeRatio);
		AddNullMask(builder, NullMask);
		return EndIHitTimeScaleRatio(builder);
	}

	public static void StartIHitTimeScaleRatio(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTimeRatio(FlatBufferBuilder builder, float timeRatio)
	{
		builder.AddFloat(0, timeRatio, 0.0);
	}

	public static void AddMaxExtraTime(FlatBufferBuilder builder, float maxExtraTime)
	{
		builder.AddFloat(1, maxExtraTime, 0.0);
	}

	public static void AddValueRatio(FlatBufferBuilder builder, float valueRatio)
	{
		builder.AddFloat(2, valueRatio, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IHitTimeScaleRatio> EndIHitTimeScaleRatio(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitTimeScaleRatio>(builder.EndTable());
	}

	public IHitTimeScaleRatioT UnPack()
	{
		IHitTimeScaleRatioT hitTimeScaleRatioT = new IHitTimeScaleRatioT();
		UnPackTo(hitTimeScaleRatioT);
		return hitTimeScaleRatioT;
	}

	public void UnPackTo(IHitTimeScaleRatioT _o)
	{
		_o.TimeRatio = TimeRatio;
		_o.MaxExtraTime = MaxExtraTime;
		_o.ValueRatio = ValueRatio;
		_o.NullMask = NullMask;
	}

	public static Offset<IHitTimeScaleRatio> Pack(FlatBufferBuilder builder, IHitTimeScaleRatioT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitTimeScaleRatio(builder, _o.TimeRatio, _o.MaxExtraTime, _o.ValueRatio, _o.NullMask);
	}
}
