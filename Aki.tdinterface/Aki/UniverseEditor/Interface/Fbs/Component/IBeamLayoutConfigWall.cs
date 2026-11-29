using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBeamLayoutConfigWall : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBeamLayoutType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBeamLayoutType.BeamWall;
			}
			return (EBeamLayoutType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Count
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

	public float Distance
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBeamLayoutConfigWall GetRootAsIBeamLayoutConfigWall(ByteBuffer _bb)
	{
		return GetRootAsIBeamLayoutConfigWall(_bb, default);
	}

	public static IBeamLayoutConfigWall GetRootAsIBeamLayoutConfigWall(ByteBuffer _bb, IBeamLayoutConfigWall obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBeamLayoutConfigWall __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBeamLayoutConfigWall> CreateIBeamLayoutConfigWall(FlatBufferBuilder builder, EBeamLayoutType Type = EBeamLayoutType.BeamWall, int Count = 0, float Distance = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDistance(builder, Distance);
		AddCount(builder, Count);
		AddType(builder, Type);
		return EndIBeamLayoutConfigWall(builder);
	}

	public static void StartIBeamLayoutConfigWall(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EBeamLayoutType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(1, count, 0);
	}

	public static void AddDistance(FlatBufferBuilder builder, float distance)
	{
		builder.AddFloat(2, distance, 0.0);
	}

	public static Offset<IBeamLayoutConfigWall> EndIBeamLayoutConfigWall(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBeamLayoutConfigWall>(builder.EndTable());
	}

	public IBeamLayoutConfigWallT UnPack()
	{
		IBeamLayoutConfigWallT beamLayoutConfigWallT = new IBeamLayoutConfigWallT();
		UnPackTo(beamLayoutConfigWallT);
		return beamLayoutConfigWallT;
	}

	public void UnPackTo(IBeamLayoutConfigWallT _o)
	{
		_o.Type = Type;
		_o.Count = Count;
		_o.Distance = Distance;
	}

	public static Offset<IBeamLayoutConfigWall> Pack(FlatBufferBuilder builder, IBeamLayoutConfigWallT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBeamLayoutConfigWall(builder, _o.Type, _o.Count, _o.Distance);
	}
}
