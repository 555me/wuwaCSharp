using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallWholeSpawnMode : IFlatbufferObject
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

	public TAirWallSpawnStyle SpawnStyleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAirWallSpawnStyle.NONE;
			}
			return (TAirWallSpawnStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Thickness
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

	public float Height
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Depth
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IAirWallWholeSpawnMode GetRootAsIAirWallWholeSpawnMode(ByteBuffer _bb)
	{
		return GetRootAsIAirWallWholeSpawnMode(_bb, default);
	}

	public static IAirWallWholeSpawnMode GetRootAsIAirWallWholeSpawnMode(ByteBuffer _bb, IAirWallWholeSpawnMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallWholeSpawnMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SpawnStyle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAirWallAlongSplineStyle SpawnStyleAsIAirWallAlongSplineStyle()
	{
		return this.SpawnStyle<IAirWallAlongSplineStyle>().Value;
	}

	public IAirWallBothSidesStyle SpawnStyleAsIAirWallBothSidesStyle()
	{
		return this.SpawnStyle<IAirWallBothSidesStyle>().Value;
	}

	public static Offset<IAirWallWholeSpawnMode> CreateIAirWallWholeSpawnMode(FlatBufferBuilder builder, EAirWallSpawnMode Type = EAirWallSpawnMode.Whole, TAirWallSpawnStyle SpawnStyle_type = TAirWallSpawnStyle.NONE, int SpawnStyleOffset = 0, float Thickness = 0f, float Height = 0f, float Depth = 0f)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDepth(builder, Depth);
		AddHeight(builder, Height);
		AddThickness(builder, Thickness);
		AddSpawnStyle(builder, SpawnStyleOffset);
		AddSpawnStyleType(builder, SpawnStyle_type);
		AddType(builder, Type);
		return EndIAirWallWholeSpawnMode(builder);
	}

	public static void StartIAirWallWholeSpawnMode(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EAirWallSpawnMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpawnStyleType(FlatBufferBuilder builder, TAirWallSpawnStyle spawnStyleType)
	{
		builder.AddByte(1, (byte)spawnStyleType, (byte)0);
	}

	public static void AddSpawnStyle(FlatBufferBuilder builder, int spawnStyleOffset)
	{
		builder.AddOffset(2, spawnStyleOffset, 0);
	}

	public static void AddThickness(FlatBufferBuilder builder, float thickness)
	{
		builder.AddFloat(3, thickness, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(4, height, 0.0);
	}

	public static void AddDepth(FlatBufferBuilder builder, float depth)
	{
		builder.AddFloat(5, depth, 0.0);
	}

	public static Offset<IAirWallWholeSpawnMode> EndIAirWallWholeSpawnMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirWallWholeSpawnMode>(builder.EndTable());
	}

	public IAirWallWholeSpawnModeT UnPack()
	{
		IAirWallWholeSpawnModeT airWallWholeSpawnModeT = new IAirWallWholeSpawnModeT();
		UnPackTo(airWallWholeSpawnModeT);
		return airWallWholeSpawnModeT;
	}

	public void UnPackTo(IAirWallWholeSpawnModeT _o)
	{
		_o.Type = Type;
		_o.SpawnStyle = new TAirWallSpawnStyleUnion();
		_o.SpawnStyle.Type = SpawnStyleType;
		switch (SpawnStyleType)
		{
		case TAirWallSpawnStyle.IAirWallAlongSplineStyle:
			_o.SpawnStyle.Value = (this.SpawnStyle<IAirWallAlongSplineStyle>().HasValue ? this.SpawnStyle<IAirWallAlongSplineStyle>().Value.UnPack() : null);
			break;
		case TAirWallSpawnStyle.IAirWallBothSidesStyle:
			_o.SpawnStyle.Value = (this.SpawnStyle<IAirWallBothSidesStyle>().HasValue ? this.SpawnStyle<IAirWallBothSidesStyle>().Value.UnPack() : null);
			break;
		}
		_o.Thickness = Thickness;
		_o.Height = Height;
		_o.Depth = Depth;
	}

	public static Offset<IAirWallWholeSpawnMode> Pack(FlatBufferBuilder builder, IAirWallWholeSpawnModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAirWallSpawnStyle spawnStyle_type = ((_o.SpawnStyle != null) ? _o.SpawnStyle.Type : TAirWallSpawnStyle.NONE);
		int spawnStyleOffset = ((_o.SpawnStyle != null) ? TAirWallSpawnStyleUnion.Pack(builder, _o.SpawnStyle) : 0);
		return CreateIAirWallWholeSpawnMode(builder, _o.Type, spawnStyle_type, spawnStyleOffset, _o.Thickness, _o.Height, _o.Depth);
	}
}
