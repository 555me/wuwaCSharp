using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ISplineEffectTipsActor : IFlatbufferObject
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

	public int EntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static ISplineEffectTipsActor GetRootAsISplineEffectTipsActor(ByteBuffer _bb)
	{
		return GetRootAsISplineEffectTipsActor(_bb, default);
	}

	public static ISplineEffectTipsActor GetRootAsISplineEffectTipsActor(ByteBuffer _bb, ISplineEffectTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineEffectTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISplineEffectTipsActor> CreateISplineEffectTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, int EntityId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndISplineEffectTipsActor(builder);
	}

	public static void StartISplineEffectTipsActor(FlatBufferBuilder builder)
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

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISplineEffectTipsActor> EndISplineEffectTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineEffectTipsActor>(builder.EndTable());
	}

	public ISplineEffectTipsActorT UnPack()
	{
		ISplineEffectTipsActorT splineEffectTipsActorT = new ISplineEffectTipsActorT();
		UnPackTo(splineEffectTipsActorT);
		return splineEffectTipsActorT;
	}

	public void UnPackTo(ISplineEffectTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.EntityId = EntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<ISplineEffectTipsActor> Pack(FlatBufferBuilder builder, ISplineEffectTipsActorT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISplineEffectTipsActor(builder, _o.Type, _o.ColorType, _o.EntityId, _o.NullMask);
	}
}
