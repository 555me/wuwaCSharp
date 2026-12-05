using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraTransition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelSequenceTransition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelSequenceTransition.Camera;
			}
			return (ELevelSequenceTransition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static ICameraTransition GetRootAsICameraTransition(ByteBuffer _bb)
	{
		return GetRootAsICameraTransition(_bb, default);
	}

	public static ICameraTransition GetRootAsICameraTransition(ByteBuffer _bb, ICameraTransition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraTransition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraTransition> CreateICameraTransition(FlatBufferBuilder builder, ELevelSequenceTransition Type = ELevelSequenceTransition.Camera, float Duration = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDuration(builder, Duration);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICameraTransition(builder);
	}

	public static void StartICameraTransition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelSequenceTransition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(1, duration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICameraTransition> EndICameraTransition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraTransition>(builder.EndTable());
	}

	public ICameraTransitionT UnPack()
	{
		ICameraTransitionT cameraTransitionT = new ICameraTransitionT();
		UnPackTo(cameraTransitionT);
		return cameraTransitionT;
	}

	public void UnPackTo(ICameraTransitionT _o)
	{
		_o.Type = Type;
		_o.Duration = Duration;
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraTransition> Pack(FlatBufferBuilder builder, ICameraTransitionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICameraTransition(builder, _o.Type, _o.Duration, _o.NullMask);
	}
}
