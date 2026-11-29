using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFaceExpressionPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorFaceExpressionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorFaceExpressionType.Play;
			}
			return (EActorFaceExpressionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FaceExpressionId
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

	public float DelayTime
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

	public static IActorFaceExpressionPlay GetRootAsIActorFaceExpressionPlay(ByteBuffer _bb)
	{
		return GetRootAsIActorFaceExpressionPlay(_bb, default);
	}

	public static IActorFaceExpressionPlay GetRootAsIActorFaceExpressionPlay(ByteBuffer _bb, IActorFaceExpressionPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFaceExpressionPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorFaceExpressionPlay> CreateIActorFaceExpressionPlay(FlatBufferBuilder builder, EActorFaceExpressionType Type = EActorFaceExpressionType.Play, int FaceExpressionId = 0, float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDelayTime(builder, DelayTime);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIActorFaceExpressionPlay(builder);
	}

	public static void StartIActorFaceExpressionPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EActorFaceExpressionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(1, faceExpressionId, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(2, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IActorFaceExpressionPlay> EndIActorFaceExpressionPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFaceExpressionPlay>(builder.EndTable());
	}

	public IActorFaceExpressionPlayT UnPack()
	{
		IActorFaceExpressionPlayT actorFaceExpressionPlayT = new IActorFaceExpressionPlayT();
		UnPackTo(actorFaceExpressionPlayT);
		return actorFaceExpressionPlayT;
	}

	public void UnPackTo(IActorFaceExpressionPlayT _o)
	{
		_o.Type = Type;
		_o.FaceExpressionId = FaceExpressionId;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorFaceExpressionPlay> Pack(FlatBufferBuilder builder, IActorFaceExpressionPlayT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorFaceExpressionPlay(builder, _o.Type, _o.FaceExpressionId, _o.DelayTime, _o.NullMask);
	}
}
