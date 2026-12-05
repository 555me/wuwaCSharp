using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ICylinderSectorTipsActor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETipsActorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETipsActorType.Sphere;
			}
			return (ETipsActorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETipsActorColorType ColorType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETipsActorColorType.Inner;
			}
			return (ETipsActorColorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Radius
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

	public float Height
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

	public float Angle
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ICylinderSectorTipsActor GetRootAsICylinderSectorTipsActor(ByteBuffer _bb)
	{
		return GetRootAsICylinderSectorTipsActor(_bb, default);
	}

	public static ICylinderSectorTipsActor GetRootAsICylinderSectorTipsActor(ByteBuffer _bb, ICylinderSectorTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICylinderSectorTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICylinderSectorTipsActor> CreateICylinderSectorTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, float Radius = 0f, float Height = 0f, float Angle = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddAngle(builder, Angle);
		AddHeight(builder, Height);
		AddRadius(builder, Radius);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndICylinderSectorTipsActor(builder);
	}

	public static void StartICylinderSectorTipsActor(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ETipsActorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddColorType(FlatBufferBuilder builder, ETipsActorColorType colorType)
	{
		builder.AddByte(1, (byte)colorType, (byte)0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(2, radius, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(3, height, 0.0);
	}

	public static void AddAngle(FlatBufferBuilder builder, float angle)
	{
		builder.AddFloat(4, angle, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICylinderSectorTipsActor> EndICylinderSectorTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICylinderSectorTipsActor>(builder.EndTable());
	}

	public ICylinderSectorTipsActorT UnPack()
	{
		ICylinderSectorTipsActorT cylinderSectorTipsActorT = new ICylinderSectorTipsActorT();
		UnPackTo(cylinderSectorTipsActorT);
		return cylinderSectorTipsActorT;
	}

	public void UnPackTo(ICylinderSectorTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.Radius = Radius;
		_o.Height = Height;
		_o.Angle = Angle;
		_o.NullMask = NullMask;
	}

	public static Offset<ICylinderSectorTipsActor> Pack(FlatBufferBuilder builder, ICylinderSectorTipsActorT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICylinderSectorTipsActor(builder, _o.Type, _o.ColorType, _o.Radius, _o.Height, _o.Angle, _o.NullMask);
	}
}
