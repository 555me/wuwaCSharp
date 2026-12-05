using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallAlongSplineStyle : IFlatbufferObject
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

	public EAirWallAlignType AlignType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAirWallAlignType.Center;
			}
			return (EAirWallAlignType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IAirWallCover? Cover
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAirWallCover).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAirWallAlongSplineStyle GetRootAsIAirWallAlongSplineStyle(ByteBuffer _bb)
	{
		return GetRootAsIAirWallAlongSplineStyle(_bb, default);
	}

	public static IAirWallAlongSplineStyle GetRootAsIAirWallAlongSplineStyle(ByteBuffer _bb, IAirWallAlongSplineStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallAlongSplineStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirWallAlongSplineStyle> CreateIAirWallAlongSplineStyle(FlatBufferBuilder builder, EAirWallSpawnStyle Type = EAirWallSpawnStyle.AlongSpline, EAirWallAlignType AlignType = EAirWallAlignType.Center, Offset<IAirWallCover> CoverOffset = default(Offset<IAirWallCover>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCover(builder, CoverOffset);
		AddAlignType(builder, AlignType);
		AddType(builder, Type);
		return EndIAirWallAlongSplineStyle(builder);
	}

	public static void StartIAirWallAlongSplineStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EAirWallSpawnStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAlignType(FlatBufferBuilder builder, EAirWallAlignType alignType)
	{
		builder.AddByte(1, (byte)alignType, (byte)0);
	}

	public static void AddCover(FlatBufferBuilder builder, Offset<IAirWallCover> coverOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, coverOffset.Value, 0);
	}

	public static Offset<IAirWallAlongSplineStyle> EndIAirWallAlongSplineStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirWallAlongSplineStyle>(builder.EndTable());
	}

	public IAirWallAlongSplineStyleT UnPack()
	{
		IAirWallAlongSplineStyleT airWallAlongSplineStyleT = new IAirWallAlongSplineStyleT();
		UnPackTo(airWallAlongSplineStyleT);
		return airWallAlongSplineStyleT;
	}

	public void UnPackTo(IAirWallAlongSplineStyleT _o)
	{
		_o.Type = Type;
		_o.AlignType = AlignType;
		_o.Cover = (Cover.HasValue ? Cover.Value.UnPack() : null);
	}

	public static Offset<IAirWallAlongSplineStyle> Pack(FlatBufferBuilder builder, IAirWallAlongSplineStyleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAirWallCover> coverOffset = ((_o.Cover == null) ? default(Offset<IAirWallCover>) : IAirWallCover.Pack(builder, _o.Cover));
		return CreateIAirWallAlongSplineStyle(builder, _o.Type, _o.AlignType, coverOffset);
	}
}
