using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct INoiseBubbleTipsActor : IFlatbufferObject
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

	public ENoiseBubbleColor Color
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ENoiseBubbleColor.Green;
			}
			return (ENoiseBubbleColor)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static INoiseBubbleTipsActor GetRootAsINoiseBubbleTipsActor(ByteBuffer _bb)
	{
		return GetRootAsINoiseBubbleTipsActor(_bb, default);
	}

	public static INoiseBubbleTipsActor GetRootAsINoiseBubbleTipsActor(ByteBuffer _bb, INoiseBubbleTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoiseBubbleTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INoiseBubbleTipsActor> CreateINoiseBubbleTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, ENoiseBubbleColor Color = ENoiseBubbleColor.Green, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddColor(builder, Color);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndINoiseBubbleTipsActor(builder);
	}

	public static void StartINoiseBubbleTipsActor(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETipsActorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddColorType(FlatBufferBuilder builder, ETipsActorColorType colorType)
	{
		builder.AddByte(1, (byte)colorType, (byte)0);
	}

	public static void AddColor(FlatBufferBuilder builder, ENoiseBubbleColor color)
	{
		builder.AddByte(2, (byte)color, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<INoiseBubbleTipsActor> EndINoiseBubbleTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INoiseBubbleTipsActor>(builder.EndTable());
	}

	public INoiseBubbleTipsActorT UnPack()
	{
		INoiseBubbleTipsActorT noiseBubbleTipsActorT = new INoiseBubbleTipsActorT();
		UnPackTo(noiseBubbleTipsActorT);
		return noiseBubbleTipsActorT;
	}

	public void UnPackTo(INoiseBubbleTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.Color = Color;
		_o.NullMask = NullMask;
	}

	public static Offset<INoiseBubbleTipsActor> Pack(FlatBufferBuilder builder, INoiseBubbleTipsActorT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINoiseBubbleTipsActor(builder, _o.Type, _o.ColorType, _o.Color, _o.NullMask);
	}
}
