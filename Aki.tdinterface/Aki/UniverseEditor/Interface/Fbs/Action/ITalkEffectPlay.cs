using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkEffectPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkEffectActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkEffectActionType.Play;
			}
			return (ETalkEffectActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITalkCommonEffect? Effect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkCommonEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool KeepPlay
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

	public string EffectKey
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static ITalkEffectPlay GetRootAsITalkEffectPlay(ByteBuffer _bb)
	{
		return GetRootAsITalkEffectPlay(_bb, default);
	}

	public static ITalkEffectPlay GetRootAsITalkEffectPlay(ByteBuffer _bb, ITalkEffectPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkEffectPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectKeyBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetEffectKeyArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ITalkEffectPlay> CreateITalkEffectPlay(FlatBufferBuilder builder, ETalkEffectActionType Type = ETalkEffectActionType.Play, Offset<ITalkCommonEffect> EffectOffset = default(Offset<ITalkCommonEffect>), bool KeepPlay = false, StringOffset EffectKeyOffset = default(StringOffset), float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDelayTime(builder, DelayTime);
		AddEffectKey(builder, EffectKeyOffset);
		AddEffect(builder, EffectOffset);
		AddNullMask(builder, NullMask);
		AddKeepPlay(builder, KeepPlay);
		AddType(builder, Type);
		return EndITalkEffectPlay(builder);
	}

	public static void StartITalkEffectPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkEffectActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffect(FlatBufferBuilder builder, Offset<ITalkCommonEffect> effectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectOffset.Value, 0);
	}

	public static void AddKeepPlay(FlatBufferBuilder builder, bool keepPlay)
	{
		builder.AddBool(2, keepPlay, false);
	}

	public static void AddEffectKey(FlatBufferBuilder builder, StringOffset effectKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, effectKeyOffset.Value, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(4, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ITalkEffectPlay> EndITalkEffectPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkEffectPlay>(builder.EndTable());
	}

	public ITalkEffectPlayT UnPack()
	{
		ITalkEffectPlayT talkEffectPlayT = new ITalkEffectPlayT();
		UnPackTo(talkEffectPlayT);
		return talkEffectPlayT;
	}

	public void UnPackTo(ITalkEffectPlayT _o)
	{
		_o.Type = Type;
		_o.Effect = (Effect.HasValue ? Effect.Value.UnPack() : null);
		_o.KeepPlay = KeepPlay;
		_o.EffectKey = EffectKey;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkEffectPlay> Pack(FlatBufferBuilder builder, ITalkEffectPlayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITalkCommonEffect> effectOffset = ((_o.Effect == null) ? default(Offset<ITalkCommonEffect>) : ITalkCommonEffect.Pack(builder, _o.Effect));
		StringOffset effectKeyOffset = ((_o.EffectKey == null) ? default(StringOffset) : builder.CreateString(_o.EffectKey));
		return CreateITalkEffectPlay(builder, _o.Type, effectOffset, _o.KeepPlay, effectKeyOffset, _o.DelayTime, _o.NullMask);
	}
}
