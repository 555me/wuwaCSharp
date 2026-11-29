using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOnetimeGamepadShake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGamepadShakeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGamepadShakeType.Onetime;
			}
			return (EGamepadShakeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsIgnoreTimeDilation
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

	public string GamepadShakeTag
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IOnetimeGamepadShake GetRootAsIOnetimeGamepadShake(ByteBuffer _bb)
	{
		return GetRootAsIOnetimeGamepadShake(_bb, default);
	}

	public static IOnetimeGamepadShake GetRootAsIOnetimeGamepadShake(ByteBuffer _bb, IOnetimeGamepadShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnetimeGamepadShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGamepadShakeTagBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetGamepadShakeTagArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IOnetimeGamepadShake> CreateIOnetimeGamepadShake(FlatBufferBuilder builder, EGamepadShakeType Type = EGamepadShakeType.Onetime, bool IsIgnoreTimeDilation = false, StringOffset GamepadShakeTagOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddGamepadShakeTag(builder, GamepadShakeTagOffset);
		AddNullMask(builder, NullMask);
		AddIsIgnoreTimeDilation(builder, IsIgnoreTimeDilation);
		AddType(builder, Type);
		return EndIOnetimeGamepadShake(builder);
	}

	public static void StartIOnetimeGamepadShake(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGamepadShakeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsIgnoreTimeDilation(FlatBufferBuilder builder, bool isIgnoreTimeDilation)
	{
		builder.AddBool(1, isIgnoreTimeDilation, false);
	}

	public static void AddGamepadShakeTag(FlatBufferBuilder builder, StringOffset gamepadShakeTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, gamepadShakeTagOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IOnetimeGamepadShake> EndIOnetimeGamepadShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnetimeGamepadShake>(builder.EndTable());
	}

	public IOnetimeGamepadShakeT UnPack()
	{
		IOnetimeGamepadShakeT onetimeGamepadShakeT = new IOnetimeGamepadShakeT();
		UnPackTo(onetimeGamepadShakeT);
		return onetimeGamepadShakeT;
	}

	public void UnPackTo(IOnetimeGamepadShakeT _o)
	{
		_o.Type = Type;
		_o.IsIgnoreTimeDilation = IsIgnoreTimeDilation;
		_o.GamepadShakeTag = GamepadShakeTag;
		_o.NullMask = NullMask;
	}

	public static Offset<IOnetimeGamepadShake> Pack(FlatBufferBuilder builder, IOnetimeGamepadShakeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset gamepadShakeTagOffset = ((_o.GamepadShakeTag == null) ? default(StringOffset) : builder.CreateString(_o.GamepadShakeTag));
		return CreateIOnetimeGamepadShake(builder, _o.Type, _o.IsIgnoreTimeDilation, gamepadShakeTagOffset, _o.NullMask);
	}
}
