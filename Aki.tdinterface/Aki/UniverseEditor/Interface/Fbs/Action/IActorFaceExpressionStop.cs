using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFaceExpressionStop : IFlatbufferObject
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

	public float DelayTime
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

	public static IActorFaceExpressionStop GetRootAsIActorFaceExpressionStop(ByteBuffer _bb)
	{
		return GetRootAsIActorFaceExpressionStop(_bb, default);
	}

	public static IActorFaceExpressionStop GetRootAsIActorFaceExpressionStop(ByteBuffer _bb, IActorFaceExpressionStop obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFaceExpressionStop __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorFaceExpressionStop> CreateIActorFaceExpressionStop(FlatBufferBuilder builder, EActorFaceExpressionType Type = EActorFaceExpressionType.Play, float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDelayTime(builder, DelayTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIActorFaceExpressionStop(builder);
	}

	public static void StartIActorFaceExpressionStop(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EActorFaceExpressionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IActorFaceExpressionStop> EndIActorFaceExpressionStop(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFaceExpressionStop>(builder.EndTable());
	}

	public IActorFaceExpressionStopT UnPack()
	{
		IActorFaceExpressionStopT actorFaceExpressionStopT = new IActorFaceExpressionStopT();
		UnPackTo(actorFaceExpressionStopT);
		return actorFaceExpressionStopT;
	}

	public void UnPackTo(IActorFaceExpressionStopT _o)
	{
		_o.Type = Type;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorFaceExpressionStop> Pack(FlatBufferBuilder builder, IActorFaceExpressionStopT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorFaceExpressionStop(builder, _o.Type, _o.DelayTime, _o.NullMask);
	}
}
