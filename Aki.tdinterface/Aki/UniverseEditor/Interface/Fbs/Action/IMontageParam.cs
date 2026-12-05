using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IMontageId? MontageId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepPose
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float DelayTime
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

	public static IMontageParam GetRootAsIMontageParam(ByteBuffer _bb)
	{
		return GetRootAsIMontageParam(_bb, default);
	}

	public static IMontageParam GetRootAsIMontageParam(ByteBuffer _bb, IMontageParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMontageParam> CreateIMontageParam(FlatBufferBuilder builder, Offset<IMontageId> MontageIdOffset = default(Offset<IMontageId>), bool IsLoop = false, bool KeepPose = false, float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDelayTime(builder, DelayTime);
		AddMontageId(builder, MontageIdOffset);
		AddNullMask(builder, NullMask);
		AddKeepPose(builder, KeepPose);
		AddIsLoop(builder, IsLoop);
		return EndIMontageParam(builder);
	}

	public static void StartIMontageParam(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMontageId(FlatBufferBuilder builder, Offset<IMontageId> montageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montageIdOffset.Value, 0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(1, isLoop, false);
	}

	public static void AddKeepPose(FlatBufferBuilder builder, bool keepPose)
	{
		builder.AddBool(2, keepPose, false);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(3, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMontageParam> EndIMontageParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageParam>(builder.EndTable());
	}

	public IMontageParamT UnPack()
	{
		IMontageParamT montageParamT = new IMontageParamT();
		UnPackTo(montageParamT);
		return montageParamT;
	}

	public void UnPackTo(IMontageParamT _o)
	{
		_o.MontageId = (MontageId.HasValue ? MontageId.Value.UnPack() : null);
		_o.IsLoop = IsLoop;
		_o.KeepPose = KeepPose;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IMontageParam> Pack(FlatBufferBuilder builder, IMontageParamT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> montageIdOffset = ((_o.MontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.MontageId));
		return CreateIMontageParam(builder, montageIdOffset, _o.IsLoop, _o.KeepPose, _o.DelayTime, _o.NullMask);
	}
}
