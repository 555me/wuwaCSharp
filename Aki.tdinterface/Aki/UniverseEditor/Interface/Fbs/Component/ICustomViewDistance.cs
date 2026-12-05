using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICustomViewDistance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EViewDistanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EViewDistanceType.Low;
			}
			return (EViewDistanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Distance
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomViewDistance GetRootAsICustomViewDistance(ByteBuffer _bb)
	{
		return GetRootAsICustomViewDistance(_bb, default);
	}

	public static ICustomViewDistance GetRootAsICustomViewDistance(ByteBuffer _bb, ICustomViewDistance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomViewDistance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomViewDistance> CreateICustomViewDistance(FlatBufferBuilder builder, EViewDistanceType Type = EViewDistanceType.Low, int Distance = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDistance(builder, Distance);
		AddType(builder, Type);
		return EndICustomViewDistance(builder);
	}

	public static void StartICustomViewDistance(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EViewDistanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDistance(FlatBufferBuilder builder, int distance)
	{
		builder.AddInt(1, distance, 0);
	}

	public static Offset<ICustomViewDistance> EndICustomViewDistance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomViewDistance>(builder.EndTable());
	}

	public ICustomViewDistanceT UnPack()
	{
		ICustomViewDistanceT customViewDistanceT = new ICustomViewDistanceT();
		UnPackTo(customViewDistanceT);
		return customViewDistanceT;
	}

	public void UnPackTo(ICustomViewDistanceT _o)
	{
		_o.Type = Type;
		_o.Distance = Distance;
	}

	public static Offset<ICustomViewDistance> Pack(FlatBufferBuilder builder, ICustomViewDistanceT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICustomViewDistance(builder, _o.Type, _o.Distance);
	}
}
