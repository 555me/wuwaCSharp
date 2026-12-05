using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IHollowSphereTipsActor : IFlatbufferObject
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IHollowSphereTipsActor GetRootAsIHollowSphereTipsActor(ByteBuffer _bb)
	{
		return GetRootAsIHollowSphereTipsActor(_bb, default);
	}

	public static IHollowSphereTipsActor GetRootAsIHollowSphereTipsActor(ByteBuffer _bb, IHollowSphereTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHollowSphereTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHollowSphereTipsActor> CreateIHollowSphereTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, float Radius = 0f, float InnerRadius = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddInnerRadius(builder, InnerRadius);
		AddRadius(builder, Radius);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndIHollowSphereTipsActor(builder);
	}

	public static void StartIHollowSphereTipsActor(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IHollowSphereTipsActor> EndIHollowSphereTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHollowSphereTipsActor>(builder.EndTable());
	}

	public IHollowSphereTipsActorT UnPack()
	{
		IHollowSphereTipsActorT hollowSphereTipsActorT = new IHollowSphereTipsActorT();
		UnPackTo(hollowSphereTipsActorT);
		return hollowSphereTipsActorT;
	}

	public void UnPackTo(IHollowSphereTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.Radius = Radius;
		_o.InnerRadius = InnerRadius;
		_o.NullMask = NullMask;
	}

	public static Offset<IHollowSphereTipsActor> Pack(FlatBufferBuilder builder, IHollowSphereTipsActorT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHollowSphereTipsActor(builder, _o.Type, _o.ColorType, _o.Radius, _o.InnerRadius, _o.NullMask);
	}
}
