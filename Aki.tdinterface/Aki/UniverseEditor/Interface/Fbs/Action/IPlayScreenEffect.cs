using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayScreenEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectType.Effect;
			}
			return (EEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float DestroyTime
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

	public string BindSubScreenKey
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

	public static IPlayScreenEffect GetRootAsIPlayScreenEffect(ByteBuffer _bb)
	{
		return GetRootAsIPlayScreenEffect(_bb, default);
	}

	public static IPlayScreenEffect GetRootAsIPlayScreenEffect(ByteBuffer _bb, IPlayScreenEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayScreenEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetBindSubScreenKeyBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBindSubScreenKeyArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IPlayScreenEffect> CreateIPlayScreenEffect(FlatBufferBuilder builder, EEffectType Type = EEffectType.Effect, StringOffset PathOffset = default(StringOffset), float DestroyTime = 0f, StringOffset BindSubScreenKeyOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBindSubScreenKey(builder, BindSubScreenKeyOffset);
		AddDestroyTime(builder, DestroyTime);
		AddPath(builder, PathOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIPlayScreenEffect(builder);
	}

	public static void StartIPlayScreenEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathOffset.Value, 0);
	}

	public static void AddDestroyTime(FlatBufferBuilder builder, float destroyTime)
	{
		builder.AddFloat(2, destroyTime, 0.0);
	}

	public static void AddBindSubScreenKey(FlatBufferBuilder builder, StringOffset bindSubScreenKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, bindSubScreenKeyOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPlayScreenEffect> EndIPlayScreenEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayScreenEffect>(builder.EndTable());
	}

	public IPlayScreenEffectT UnPack()
	{
		IPlayScreenEffectT playScreenEffectT = new IPlayScreenEffectT();
		UnPackTo(playScreenEffectT);
		return playScreenEffectT;
	}

	public void UnPackTo(IPlayScreenEffectT _o)
	{
		_o.Type = Type;
		_o.Path = Path;
		_o.DestroyTime = DestroyTime;
		_o.BindSubScreenKey = BindSubScreenKey;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayScreenEffect> Pack(FlatBufferBuilder builder, IPlayScreenEffectT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		StringOffset bindSubScreenKeyOffset = ((_o.BindSubScreenKey == null) ? default(StringOffset) : builder.CreateString(_o.BindSubScreenKey));
		return CreateIPlayScreenEffect(builder, _o.Type, pathOffset, _o.DestroyTime, bindSubScreenKeyOffset, _o.NullMask);
	}
}
