using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmotePlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorFxEmoteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorFxEmoteType.Play;
			}
			return (EActorFxEmoteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long FxEmoteId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public IActorFxEmoteOverrideConfig? OverrideConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IActorFxEmoteOverrideConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public bool LoopPlay
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepPlay
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IActorFxEmotePlay GetRootAsIActorFxEmotePlay(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmotePlay(_bb, default);
	}

	public static IActorFxEmotePlay GetRootAsIActorFxEmotePlay(ByteBuffer _bb, IActorFxEmotePlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmotePlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorFxEmotePlay> CreateIActorFxEmotePlay(FlatBufferBuilder builder, EActorFxEmoteType Type = EActorFxEmoteType.Play, long FxEmoteId = 0L, Offset<IActorFxEmoteOverrideConfig> OverrideConfigOffset = default(Offset<IActorFxEmoteOverrideConfig>), float DelayTime = 0f, bool LoopPlay = false, bool KeepPlay = false, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddFxEmoteId(builder, FxEmoteId);
		AddDelayTime(builder, DelayTime);
		AddOverrideConfig(builder, OverrideConfigOffset);
		AddNullMask(builder, NullMask);
		AddKeepPlay(builder, KeepPlay);
		AddLoopPlay(builder, LoopPlay);
		AddType(builder, Type);
		return EndIActorFxEmotePlay(builder);
	}

	public static void StartIActorFxEmotePlay(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EActorFxEmoteType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFxEmoteId(FlatBufferBuilder builder, long fxEmoteId)
	{
		builder.AddLong(1, fxEmoteId, 0L);
	}

	public static void AddOverrideConfig(FlatBufferBuilder builder, Offset<IActorFxEmoteOverrideConfig> overrideConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, overrideConfigOffset.Value, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(3, delayTime, 0.0);
	}

	public static void AddLoopPlay(FlatBufferBuilder builder, bool loopPlay)
	{
		builder.AddBool(4, loopPlay, false);
	}

	public static void AddKeepPlay(FlatBufferBuilder builder, bool keepPlay)
	{
		builder.AddBool(5, keepPlay, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IActorFxEmotePlay> EndIActorFxEmotePlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFxEmotePlay>(builder.EndTable());
	}

	public IActorFxEmotePlayT UnPack()
	{
		IActorFxEmotePlayT actorFxEmotePlayT = new IActorFxEmotePlayT();
		UnPackTo(actorFxEmotePlayT);
		return actorFxEmotePlayT;
	}

	public void UnPackTo(IActorFxEmotePlayT _o)
	{
		_o.Type = Type;
		_o.FxEmoteId = FxEmoteId;
		_o.OverrideConfig = (OverrideConfig.HasValue ? OverrideConfig.Value.UnPack() : null);
		_o.DelayTime = DelayTime;
		_o.LoopPlay = LoopPlay;
		_o.KeepPlay = KeepPlay;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorFxEmotePlay> Pack(FlatBufferBuilder builder, IActorFxEmotePlayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorFxEmoteOverrideConfig> overrideConfigOffset = ((_o.OverrideConfig == null) ? default(Offset<IActorFxEmoteOverrideConfig>) : IActorFxEmoteOverrideConfig.Pack(builder, _o.OverrideConfig));
		return CreateIActorFxEmotePlay(builder, _o.Type, _o.FxEmoteId, overrideConfigOffset, _o.DelayTime, _o.LoopPlay, _o.KeepPlay, _o.NullMask);
	}
}
