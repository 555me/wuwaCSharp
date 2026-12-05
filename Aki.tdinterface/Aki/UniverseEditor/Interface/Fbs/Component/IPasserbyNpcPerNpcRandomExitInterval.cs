using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcPerNpcRandomExitInterval : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcExitIntervalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcExitIntervalType.PerNpcRandom;
			}
			return (EPasserbyNpcExitIntervalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcNearSplineStartFirstExitOrder? MoveOrder
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcNearSplineStartFirstExitOrder).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float MaxInterval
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

	public float MinInterval
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcPerNpcRandomExitInterval GetRootAsIPasserbyNpcPerNpcRandomExitInterval(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcPerNpcRandomExitInterval(_bb, default);
	}

	public static IPasserbyNpcPerNpcRandomExitInterval GetRootAsIPasserbyNpcPerNpcRandomExitInterval(ByteBuffer _bb, IPasserbyNpcPerNpcRandomExitInterval obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcPerNpcRandomExitInterval __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcPerNpcRandomExitInterval> CreateIPasserbyNpcPerNpcRandomExitInterval(FlatBufferBuilder builder, EPasserbyNpcExitIntervalType Type = EPasserbyNpcExitIntervalType.PerNpcRandom, Offset<IPasserbyNpcNearSplineStartFirstExitOrder> MoveOrderOffset = default(Offset<IPasserbyNpcNearSplineStartFirstExitOrder>), float MaxInterval = 0f, float MinInterval = 0f)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMinInterval(builder, MinInterval);
		AddMaxInterval(builder, MaxInterval);
		AddMoveOrder(builder, MoveOrderOffset);
		AddType(builder, Type);
		return EndIPasserbyNpcPerNpcRandomExitInterval(builder);
	}

	public static void StartIPasserbyNpcPerNpcRandomExitInterval(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcExitIntervalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMoveOrder(FlatBufferBuilder builder, Offset<IPasserbyNpcNearSplineStartFirstExitOrder> moveOrderOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, moveOrderOffset.Value, 0);
	}

	public static void AddMaxInterval(FlatBufferBuilder builder, float maxInterval)
	{
		builder.AddFloat(2, maxInterval, 0.0);
	}

	public static void AddMinInterval(FlatBufferBuilder builder, float minInterval)
	{
		builder.AddFloat(3, minInterval, 0.0);
	}

	public static Offset<IPasserbyNpcPerNpcRandomExitInterval> EndIPasserbyNpcPerNpcRandomExitInterval(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcPerNpcRandomExitInterval>(builder.EndTable());
	}

	public IPasserbyNpcPerNpcRandomExitIntervalT UnPack()
	{
		IPasserbyNpcPerNpcRandomExitIntervalT passerbyNpcPerNpcRandomExitIntervalT = new IPasserbyNpcPerNpcRandomExitIntervalT();
		UnPackTo(passerbyNpcPerNpcRandomExitIntervalT);
		return passerbyNpcPerNpcRandomExitIntervalT;
	}

	public void UnPackTo(IPasserbyNpcPerNpcRandomExitIntervalT _o)
	{
		_o.Type = Type;
		_o.MoveOrder = (MoveOrder.HasValue ? MoveOrder.Value.UnPack() : null);
		_o.MaxInterval = MaxInterval;
		_o.MinInterval = MinInterval;
	}

	public static Offset<IPasserbyNpcPerNpcRandomExitInterval> Pack(FlatBufferBuilder builder, IPasserbyNpcPerNpcRandomExitIntervalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPasserbyNpcNearSplineStartFirstExitOrder> moveOrderOffset = ((_o.MoveOrder == null) ? default(Offset<IPasserbyNpcNearSplineStartFirstExitOrder>) : IPasserbyNpcNearSplineStartFirstExitOrder.Pack(builder, _o.MoveOrder));
		return CreateIPasserbyNpcPerNpcRandomExitInterval(builder, _o.Type, moveOrderOffset, _o.MaxInterval, _o.MinInterval);
	}
}
