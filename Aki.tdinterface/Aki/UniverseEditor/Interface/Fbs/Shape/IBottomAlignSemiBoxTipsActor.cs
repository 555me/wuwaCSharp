using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IBottomAlignSemiBoxTipsActor : IFlatbufferObject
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

	public float X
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

	public float Y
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

	public float Z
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

	public static IBottomAlignSemiBoxTipsActor GetRootAsIBottomAlignSemiBoxTipsActor(ByteBuffer _bb)
	{
		return GetRootAsIBottomAlignSemiBoxTipsActor(_bb, default);
	}

	public static IBottomAlignSemiBoxTipsActor GetRootAsIBottomAlignSemiBoxTipsActor(ByteBuffer _bb, IBottomAlignSemiBoxTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBottomAlignSemiBoxTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBottomAlignSemiBoxTipsActor> CreateIBottomAlignSemiBoxTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, float X = 0f, float Y = 0f, float Z = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddZ(builder, Z);
		AddY(builder, Y);
		AddX(builder, X);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndIBottomAlignSemiBoxTipsActor(builder);
	}

	public static void StartIBottomAlignSemiBoxTipsActor(FlatBufferBuilder builder)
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

	public static void AddX(FlatBufferBuilder builder, float x)
	{
		builder.AddFloat(2, x, 0.0);
	}

	public static void AddY(FlatBufferBuilder builder, float y)
	{
		builder.AddFloat(3, y, 0.0);
	}

	public static void AddZ(FlatBufferBuilder builder, float z)
	{
		builder.AddFloat(4, z, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IBottomAlignSemiBoxTipsActor> EndIBottomAlignSemiBoxTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBottomAlignSemiBoxTipsActor>(builder.EndTable());
	}

	public IBottomAlignSemiBoxTipsActorT UnPack()
	{
		IBottomAlignSemiBoxTipsActorT bottomAlignSemiBoxTipsActorT = new IBottomAlignSemiBoxTipsActorT();
		UnPackTo(bottomAlignSemiBoxTipsActorT);
		return bottomAlignSemiBoxTipsActorT;
	}

	public void UnPackTo(IBottomAlignSemiBoxTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.X = X;
		_o.Y = Y;
		_o.Z = Z;
		_o.NullMask = NullMask;
	}

	public static Offset<IBottomAlignSemiBoxTipsActor> Pack(FlatBufferBuilder builder, IBottomAlignSemiBoxTipsActorT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBottomAlignSemiBoxTipsActor(builder, _o.Type, _o.ColorType, _o.X, _o.Y, _o.Z, _o.NullMask);
	}
}
