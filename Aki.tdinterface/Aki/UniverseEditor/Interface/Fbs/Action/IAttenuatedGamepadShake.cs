using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAttenuatedGamepadShake : IFlatbufferObject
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

	public int CenterEntity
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

	public bool IsFollowEntityMovement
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

	public string ForceFeedbackAttenuation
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

	public float Duration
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

	public bool IsLoop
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAttenuatedGamepadShake GetRootAsIAttenuatedGamepadShake(ByteBuffer _bb)
	{
		return GetRootAsIAttenuatedGamepadShake(_bb, default);
	}

	public static IAttenuatedGamepadShake GetRootAsIAttenuatedGamepadShake(ByteBuffer _bb, IAttenuatedGamepadShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttenuatedGamepadShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetForceFeedbackAttenuationBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetForceFeedbackAttenuationArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IAttenuatedGamepadShake> CreateIAttenuatedGamepadShake(FlatBufferBuilder builder, EGamepadShakeType Type = EGamepadShakeType.Onetime, int CenterEntity = 0, bool IsFollowEntityMovement = false, StringOffset ForceFeedbackAttenuationOffset = default(StringOffset), float Duration = 0f, bool IsLoop = false)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDuration(builder, Duration);
		AddForceFeedbackAttenuation(builder, ForceFeedbackAttenuationOffset);
		AddCenterEntity(builder, CenterEntity);
		AddIsLoop(builder, IsLoop);
		AddIsFollowEntityMovement(builder, IsFollowEntityMovement);
		AddType(builder, Type);
		return EndIAttenuatedGamepadShake(builder);
	}

	public static void StartIAttenuatedGamepadShake(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EGamepadShakeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenterEntity(FlatBufferBuilder builder, int centerEntity)
	{
		builder.AddInt(1, centerEntity, 0);
	}

	public static void AddIsFollowEntityMovement(FlatBufferBuilder builder, bool isFollowEntityMovement)
	{
		builder.AddBool(2, isFollowEntityMovement, false);
	}

	public static void AddForceFeedbackAttenuation(FlatBufferBuilder builder, StringOffset forceFeedbackAttenuationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, forceFeedbackAttenuationOffset.Value, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(4, duration, 0.0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(5, isLoop, false);
	}

	public static Offset<IAttenuatedGamepadShake> EndIAttenuatedGamepadShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAttenuatedGamepadShake>(builder.EndTable());
	}

	public IAttenuatedGamepadShakeT UnPack()
	{
		IAttenuatedGamepadShakeT attenuatedGamepadShakeT = new IAttenuatedGamepadShakeT();
		UnPackTo(attenuatedGamepadShakeT);
		return attenuatedGamepadShakeT;
	}

	public void UnPackTo(IAttenuatedGamepadShakeT _o)
	{
		_o.Type = Type;
		_o.CenterEntity = CenterEntity;
		_o.IsFollowEntityMovement = IsFollowEntityMovement;
		_o.ForceFeedbackAttenuation = ForceFeedbackAttenuation;
		_o.Duration = Duration;
		_o.IsLoop = IsLoop;
	}

	public static Offset<IAttenuatedGamepadShake> Pack(FlatBufferBuilder builder, IAttenuatedGamepadShakeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset forceFeedbackAttenuationOffset = ((_o.ForceFeedbackAttenuation == null) ? default(StringOffset) : builder.CreateString(_o.ForceFeedbackAttenuation));
		return CreateIAttenuatedGamepadShake(builder, _o.Type, _o.CenterEntity, _o.IsFollowEntityMovement, forceFeedbackAttenuationOffset, _o.Duration, _o.IsLoop);
	}
}
