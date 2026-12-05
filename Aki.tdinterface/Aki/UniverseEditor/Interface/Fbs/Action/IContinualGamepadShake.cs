using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IContinualGamepadShake : IFlatbufferObject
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

	public float Duration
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

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IContinualGamepadShake GetRootAsIContinualGamepadShake(ByteBuffer _bb)
	{
		return GetRootAsIContinualGamepadShake(_bb, default);
	}

	public static IContinualGamepadShake GetRootAsIContinualGamepadShake(ByteBuffer _bb, IContinualGamepadShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IContinualGamepadShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGamepadShakeTagBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetGamepadShakeTagArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IContinualGamepadShake> CreateIContinualGamepadShake(FlatBufferBuilder builder, EGamepadShakeType Type = EGamepadShakeType.Onetime, bool IsIgnoreTimeDilation = false, float Duration = 0f, bool IsLoop = false, StringOffset GamepadShakeTagOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddGamepadShakeTag(builder, GamepadShakeTagOffset);
		AddDuration(builder, Duration);
		AddNullMask(builder, NullMask);
		AddIsLoop(builder, IsLoop);
		AddIsIgnoreTimeDilation(builder, IsIgnoreTimeDilation);
		AddType(builder, Type);
		return EndIContinualGamepadShake(builder);
	}

	public static void StartIContinualGamepadShake(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EGamepadShakeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsIgnoreTimeDilation(FlatBufferBuilder builder, bool isIgnoreTimeDilation)
	{
		builder.AddBool(1, isIgnoreTimeDilation, false);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(2, duration, 0.0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(3, isLoop, false);
	}

	public static void AddGamepadShakeTag(FlatBufferBuilder builder, StringOffset gamepadShakeTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, gamepadShakeTagOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IContinualGamepadShake> EndIContinualGamepadShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IContinualGamepadShake>(builder.EndTable());
	}

	public IContinualGamepadShakeT UnPack()
	{
		IContinualGamepadShakeT continualGamepadShakeT = new IContinualGamepadShakeT();
		UnPackTo(continualGamepadShakeT);
		return continualGamepadShakeT;
	}

	public void UnPackTo(IContinualGamepadShakeT _o)
	{
		_o.Type = Type;
		_o.IsIgnoreTimeDilation = IsIgnoreTimeDilation;
		_o.Duration = Duration;
		_o.IsLoop = IsLoop;
		_o.GamepadShakeTag = GamepadShakeTag;
		_o.NullMask = NullMask;
	}

	public static Offset<IContinualGamepadShake> Pack(FlatBufferBuilder builder, IContinualGamepadShakeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset gamepadShakeTagOffset = ((_o.GamepadShakeTag == null) ? default(StringOffset) : builder.CreateString(_o.GamepadShakeTag));
		return CreateIContinualGamepadShake(builder, _o.Type, _o.IsIgnoreTimeDilation, _o.Duration, _o.IsLoop, gamepadShakeTagOffset, _o.NullMask);
	}
}
