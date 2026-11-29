using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallCover : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Height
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAirWallCover GetRootAsIAirWallCover(ByteBuffer _bb)
	{
		return GetRootAsIAirWallCover(_bb, default);
	}

	public static IAirWallCover GetRootAsIAirWallCover(ByteBuffer _bb, IAirWallCover obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallCover __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirWallCover> CreateIAirWallCover(FlatBufferBuilder builder, float Height = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddHeight(builder, Height);
		return EndIAirWallCover(builder);
	}

	public static void StartIAirWallCover(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(0, height, 0.0);
	}

	public static Offset<IAirWallCover> EndIAirWallCover(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirWallCover>(builder.EndTable());
	}

	public IAirWallCoverT UnPack()
	{
		IAirWallCoverT airWallCoverT = new IAirWallCoverT();
		UnPackTo(airWallCoverT);
		return airWallCoverT;
	}

	public void UnPackTo(IAirWallCoverT _o)
	{
		_o.Height = Height;
	}

	public static Offset<IAirWallCover> Pack(FlatBufferBuilder builder, IAirWallCoverT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAirWallCover(builder, _o.Height);
	}
}
