using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallSpawnMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAirWallSpawnMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAirWallSpawnMode.Whole;
			}
			return (EAirWallSpawnMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAirWallSpawnMode GetRootAsIAirWallSpawnMode(ByteBuffer _bb)
	{
		return GetRootAsIAirWallSpawnMode(_bb, default);
	}

	public static IAirWallSpawnMode GetRootAsIAirWallSpawnMode(ByteBuffer _bb, IAirWallSpawnMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallSpawnMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirWallSpawnMode> CreateIAirWallSpawnMode(FlatBufferBuilder builder, EAirWallSpawnMode Type = EAirWallSpawnMode.Whole)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAirWallSpawnMode(builder);
	}

	public static void StartIAirWallSpawnMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAirWallSpawnMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAirWallSpawnMode> EndIAirWallSpawnMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirWallSpawnMode>(builder.EndTable());
	}

	public IAirWallSpawnModeT UnPack()
	{
		IAirWallSpawnModeT airWallSpawnModeT = new IAirWallSpawnModeT();
		UnPackTo(airWallSpawnModeT);
		return airWallSpawnModeT;
	}

	public void UnPackTo(IAirWallSpawnModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAirWallSpawnMode> Pack(FlatBufferBuilder builder, IAirWallSpawnModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAirWallSpawnMode(builder, _o.Type);
	}
}
