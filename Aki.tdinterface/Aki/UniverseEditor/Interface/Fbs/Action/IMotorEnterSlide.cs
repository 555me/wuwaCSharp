using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorEnterSlide : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EMotorEnterSlideMode EnterMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EMotorEnterSlideMode.Jump;
			}
			return (EMotorEnterSlideMode)__p.bb.Get(num + __p.bb_pos);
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

	public static IMotorEnterSlide GetRootAsIMotorEnterSlide(ByteBuffer _bb)
	{
		return GetRootAsIMotorEnterSlide(_bb, default);
	}

	public static IMotorEnterSlide GetRootAsIMotorEnterSlide(ByteBuffer _bb, IMotorEnterSlide obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorEnterSlide __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorEnterSlide> CreateIMotorEnterSlide(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int EntityId = 0, EMotorEnterSlideMode EnterMode = EMotorEnterSlideMode.Jump, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddEnterMode(builder, EnterMode);
		AddType(builder, Type);
		return EndIMotorEnterSlide(builder);
	}

	public static void StartIMotorEnterSlide(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddEnterMode(FlatBufferBuilder builder, EMotorEnterSlideMode enterMode)
	{
		builder.AddByte(2, (byte)enterMode, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IMotorEnterSlide> EndIMotorEnterSlide(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorEnterSlide>(builder.EndTable());
	}

	public IMotorEnterSlideT UnPack()
	{
		IMotorEnterSlideT motorEnterSlideT = new IMotorEnterSlideT();
		UnPackTo(motorEnterSlideT);
		return motorEnterSlideT;
	}

	public void UnPackTo(IMotorEnterSlideT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.EnterMode = EnterMode;
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorEnterSlide> Pack(FlatBufferBuilder builder, IMotorEnterSlideT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorEnterSlide(builder, _o.Type, _o.EntityId, _o.EnterMode, _o.NullMask);
	}
}
