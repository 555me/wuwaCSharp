using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IHollowCylinderTipsActor : IFlatbufferObject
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

	public float InnerRadius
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

	public static IHollowCylinderTipsActor GetRootAsIHollowCylinderTipsActor(ByteBuffer _bb)
	{
		return GetRootAsIHollowCylinderTipsActor(_bb, default);
	}

	public static IHollowCylinderTipsActor GetRootAsIHollowCylinderTipsActor(ByteBuffer _bb, IHollowCylinderTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHollowCylinderTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHollowCylinderTipsActor> CreateIHollowCylinderTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, float Radius = 0f, float InnerRadius = 0f, float Height = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddHeight(builder, Height);
		AddInnerRadius(builder, InnerRadius);
		AddRadius(builder, Radius);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndIHollowCylinderTipsActor(builder);
	}

	public static void StartIHollowCylinderTipsActor(FlatBufferBuilder builder)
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

	public static void AddInnerRadius(FlatBufferBuilder builder, float innerRadius)
	{
		builder.AddFloat(3, innerRadius, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(4, height, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IHollowCylinderTipsActor> EndIHollowCylinderTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHollowCylinderTipsActor>(builder.EndTable());
	}

	public IHollowCylinderTipsActorT UnPack()
	{
		IHollowCylinderTipsActorT hollowCylinderTipsActorT = new IHollowCylinderTipsActorT();
		UnPackTo(hollowCylinderTipsActorT);
		return hollowCylinderTipsActorT;
	}

	public void UnPackTo(IHollowCylinderTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.Radius = Radius;
		_o.InnerRadius = InnerRadius;
		_o.Height = Height;
		_o.NullMask = NullMask;
	}

	public static Offset<IHollowCylinderTipsActor> Pack(FlatBufferBuilder builder, IHollowCylinderTipsActorT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHollowCylinderTipsActor(builder, _o.Type, _o.ColorType, _o.Radius, _o.InnerRadius, _o.Height, _o.NullMask);
	}
}
