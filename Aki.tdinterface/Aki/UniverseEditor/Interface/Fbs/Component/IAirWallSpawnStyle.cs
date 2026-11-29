using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallSpawnStyle : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAirWallSpawnStyle GetRootAsIAirWallSpawnStyle(ByteBuffer _bb)
	{
		return GetRootAsIAirWallSpawnStyle(_bb, default);
	}

	public static IAirWallSpawnStyle GetRootAsIAirWallSpawnStyle(ByteBuffer _bb, IAirWallSpawnStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallSpawnStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirWallSpawnStyle> CreateIAirWallSpawnStyle(FlatBufferBuilder builder, EAirWallSpawnStyle Type = EAirWallSpawnStyle.AlongSpline)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAirWallSpawnStyle(builder);
	}

	public static void StartIAirWallSpawnStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAirWallSpawnStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAirWallSpawnStyle> EndIAirWallSpawnStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirWallSpawnStyle>(builder.EndTable());
	}

	public IAirWallSpawnStyleT UnPack()
	{
		IAirWallSpawnStyleT airWallSpawnStyleT = new IAirWallSpawnStyleT();
		UnPackTo(airWallSpawnStyleT);
		return airWallSpawnStyleT;
	}

	public void UnPackTo(IAirWallSpawnStyleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAirWallSpawnStyle> Pack(FlatBufferBuilder builder, IAirWallSpawnStyleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAirWallSpawnStyle(builder, _o.Type);
	}
}
