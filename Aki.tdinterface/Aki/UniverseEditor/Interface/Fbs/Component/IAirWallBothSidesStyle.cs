using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallBothSidesStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAirWallSpawnStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAirWallSpawnStyle.AlongSpline;
			}
			return (EAirWallSpawnStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float GapWidth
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAirWallBothSidesStyle GetRootAsIAirWallBothSidesStyle(ByteBuffer _bb)
	{
		return GetRootAsIAirWallBothSidesStyle(_bb, default);
	}

	public static IAirWallBothSidesStyle GetRootAsIAirWallBothSidesStyle(ByteBuffer _bb, IAirWallBothSidesStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallBothSidesStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirWallBothSidesStyle> CreateIAirWallBothSidesStyle(FlatBufferBuilder builder, EAirWallSpawnStyle Type = EAirWallSpawnStyle.AlongSpline, float GapWidth = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGapWidth(builder, GapWidth);
		AddType(builder, Type);
		return EndIAirWallBothSidesStyle(builder);
	}

	public static void StartIAirWallBothSidesStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAirWallSpawnStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGapWidth(FlatBufferBuilder builder, float gapWidth)
	{
		builder.AddFloat(1, gapWidth, 0.0);
	}

	public static Offset<IAirWallBothSidesStyle> EndIAirWallBothSidesStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirWallBothSidesStyle>(builder.EndTable());
	}

	public IAirWallBothSidesStyleT UnPack()
	{
		IAirWallBothSidesStyleT airWallBothSidesStyleT = new IAirWallBothSidesStyleT();
		UnPackTo(airWallBothSidesStyleT);
		return airWallBothSidesStyleT;
	}

	public void UnPackTo(IAirWallBothSidesStyleT _o)
	{
		_o.Type = Type;
		_o.GapWidth = GapWidth;
	}

	public static Offset<IAirWallBothSidesStyle> Pack(FlatBufferBuilder builder, IAirWallBothSidesStyleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAirWallBothSidesStyle(builder, _o.Type, _o.GapWidth);
	}
}
