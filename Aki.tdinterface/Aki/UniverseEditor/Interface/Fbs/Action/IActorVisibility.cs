using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorVisibility : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EActorVisibilityPlayMode PlayMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EActorVisibilityPlayMode.FadeIn;
			}
			return (EActorVisibilityPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActorVisibilityEffectDefault? Effect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IActorVisibilityEffectDefault).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float FadeDuration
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

	public float DelayTime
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

	public static IActorVisibility GetRootAsIActorVisibility(ByteBuffer _bb)
	{
		return GetRootAsIActorVisibility(_bb, default);
	}

	public static IActorVisibility GetRootAsIActorVisibility(ByteBuffer _bb, IActorVisibility obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorVisibility __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorVisibility> CreateIActorVisibility(FlatBufferBuilder builder, int ActorIndex = 0, EActorVisibilityPlayMode PlayMode = EActorVisibilityPlayMode.FadeIn, Offset<IActorVisibilityEffectDefault> EffectOffset = default(Offset<IActorVisibilityEffectDefault>), float FadeDuration = 0f, float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDelayTime(builder, DelayTime);
		AddFadeDuration(builder, FadeDuration);
		AddEffect(builder, EffectOffset);
		AddActorIndex(builder, ActorIndex);
		AddNullMask(builder, NullMask);
		AddPlayMode(builder, PlayMode);
		return EndIActorVisibility(builder);
	}

	public static void StartIActorVisibility(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddPlayMode(FlatBufferBuilder builder, EActorVisibilityPlayMode playMode)
	{
		builder.AddByte(1, (byte)playMode, (byte)0);
	}

	public static void AddEffect(FlatBufferBuilder builder, Offset<IActorVisibilityEffectDefault> effectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, effectOffset.Value, 0);
	}

	public static void AddFadeDuration(FlatBufferBuilder builder, float fadeDuration)
	{
		builder.AddFloat(3, fadeDuration, 0.0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(4, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IActorVisibility> EndIActorVisibility(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorVisibility>(builder.EndTable());
	}

	public IActorVisibilityT UnPack()
	{
		IActorVisibilityT actorVisibilityT = new IActorVisibilityT();
		UnPackTo(actorVisibilityT);
		return actorVisibilityT;
	}

	public void UnPackTo(IActorVisibilityT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.PlayMode = PlayMode;
		_o.Effect = (Effect.HasValue ? Effect.Value.UnPack() : null);
		_o.FadeDuration = FadeDuration;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorVisibility> Pack(FlatBufferBuilder builder, IActorVisibilityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorVisibilityEffectDefault> effectOffset = ((_o.Effect == null) ? default(Offset<IActorVisibilityEffectDefault>) : IActorVisibilityEffectDefault.Pack(builder, _o.Effect));
		return CreateIActorVisibility(builder, _o.ActorIndex, _o.PlayMode, effectOffset, _o.FadeDuration, _o.DelayTime, _o.NullMask);
	}
}
